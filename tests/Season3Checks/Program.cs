using System.Text.Json;
using WardogsOverlay;

L.Current = Lang.En;

int passed = 0;
void Check(bool result, string name)
{
    if (!result) throw new InvalidOperationException(name);
    Console.WriteLine($"PASS {name}");
    passed++;
}

DbItem Item(string slug, string name, int price, string tab = "equipment", Unlock? unlock = null) =>
    new() { Id = slug, Slug = slug, Name = name, Tab = tab, Price = price, InVendor = true, Icon = slug, Unlock = unlock };

Unlock? Read(string json)
{
    using var doc = JsonDocument.Parse(json);
    return GameData.ReadUnlock(doc.RootElement);
}

var mixed = new GameData { PatchBuild = "CL-new", PatchDate = "2026-11-25", PatchTitle = "Patch 0.32" };
var parachute = Item("basic-parachute", "Basic Parachute", 500);
var tank = Item("t-72b3", "T-72B3", 16000, "vehicles", new Unlock("Career", 20, 900) { Also = [new Unlock("Driver", 20, 250000)] });
var newerTank = Item("l2a6", "L2A6", 22000, "vehicles", new Unlock("Driver", 45, 750000));
var tankWeapon = new Weapon { Slug = tank.Slug, Name = tank.Name, Id = tank.Id, Unlock = tank.Unlock };
var existingPatch = new PatchItem { Id = "unrelated", Name = "Unrelated", Tab = "equipment" };
mixed.Items.AddRange([parachute, tank, newerTank]);
mixed.Weapons.Add(tankWeapon);
mixed.Patch.Add(existingPatch);
Season3.Apply(mixed);
Check(parachute.Price == 1250 && mixed.FromPatchNotes, "mixed catalogue gets old-value correction");
Check(mixed.PatchBuild == "CL-new" && mixed.Patch.Contains(existingPatch), "newer patch log stays visible");
Check(tank.Unlock!.Role == "Career" && tank.Unlock.Level == 20 && tank.Unlock.Also.Single().Level == 35,
    "only the Driver track changes when both tracks have the old level");
Check(tankWeapon.Unlock!.Also.Single().Level == 35 && newerTank.Unlock!.Level == 45 && newerTank.Unlock.Also.Length == 0,
    "track correction reaches both records and preserves a later level");
int changes = mixed.Patch.Sum(p => p.Changes.Count);
Season3.Apply(mixed);
Check(mixed.Patch.Sum(p => p.Changes.Count) == changes, "fallback is idempotent");
var restored = new GameData { PatchDate = "2026-11-25", PatchBuild = "CL-new" };
var restoredParachute = Item("basic-parachute", "Basic Parachute", 500);
var restoredPatch = new PatchItem { Id = restoredParachute.Id, Name = restoredParachute.Name, Tab = restoredParachute.Tab };
restoredPatch.Changes.Add(new PatchChange("database", ["price"], "1250", "500"));
restored.Items.Add(restoredParachute);
restored.Patch.Add(restoredPatch);
Season3.Apply(restored);
Check(restoredParachute.Price == 500 && !restored.FromPatchNotes, "later change log can restore an old value");

var legacy = new GameData { PatchBuild = "CL-516586" };
var legacyTank = Item("t-72b3", "T-72B3", 16000, "vehicles", new Unlock("Driver", 20, 250000));
var legacyModel = new Weapon { Id = legacyTank.Id, Slug = legacyTank.Slug, Name = legacyTank.Name, Unlock = legacyTank.Unlock };
var rangefinder = Item("infrared-range-finder", "Infrared Range Finder", 3200, "attachments");
var rangefinderAttachment = new Attachment { Slug = rangefinder.Slug, Name = rangefinder.Name, InVendor = true };
legacy.Items.AddRange([legacyTank, rangefinder]);
legacy.Weapons.Add(legacyModel);
legacy.Attachments.Add(rangefinder.Slug, rangefinderAttachment);
Season3.Apply(legacy);
Check(new[] { legacyTank.Unlock, legacyModel.Unlock }.All(u => u is { Level: 35, Also: [{ Role: "Career", Level: 200 }] }),
    "Season 2 tanks gain the Career track in both representations");
Check(!rangefinder.InVendor && !rangefinderAttachment.InVendor, "range finder is removed from all vendor representations");

var multi = Read("""{"unlocks":[{"role":"Career","level":30,"cash":50000},{"track":"Driver","level":1,"cash":0}]}""")!;
var levels = new Dictionary<string, int>();
Check(Builds.Unlocked(multi, levels) && Builds.NearestTrack(multi, levels).Role == "Driver" &&
    multi.CashFor(Builds.NearestTrack(multi, levels)) == 0, "secondary track uses default level 1 and keeps an explicit zero fee");
var immediate = Read("""{"unlock":[{"role":"Career","level":30},{"level":0}]}""")!;
Check(Builds.Unlocked(immediate, levels), "from-start alternative survives parsing");
var shared = Read("""{"unlock":{"cash":700,"tracks":[{"role":"Career","level":3},{"role":"Driver","level":4,"cash":0}]}}""")!;
Check(shared.Cash == 700 && shared.CashFor(shared.Also.Single()) == 0, "container fee applies only to tracks that omit it");
var duplicate = Read("""{"unlock":{"role":"Driver","level":7},"unlocks":[{"role":"Driver","level":7,"cash":277}]}""")!;
Check(duplicate.Cash == 277 && duplicate.Also.Length == 0, "duplicate track keeps its supplied fee");

var data = new GameData();
var discounted = Item("vendor-vest", "Vendor Vest", 1000);
var exact = Item("vendor-helmet", "Vendor Helmet", 800);
var ap = Item("ap-ammo", "Penetrator (AP)", 1400, "ammunition");
var paidUnlock = Item("earned-item", "Earned Item", 2000, unlock: new Unlock("Career", 30, 5000) { Also = [new Unlock("Driver", 5, 333)] });
data.Items.AddRange([discounted, exact, ap, paidUnlock, tank]);
DbItem? FindIcon(List<DbItem> candidates) => candidates.SingleOrDefault(x => x == discounted);
Check(PurchaseMatcher.Attribute(data, 800, null, [], null, [], [], FindIcon).What == "Vendor Vest (20% off)",
    "a full-price collision does not hide a discounted icon");
Check(PurchaseMatcher.Attribute(data, 800, null, [], null, [], ["Vendor Vest"]).What == "Vendor Vest (20% off)",
    "discounted title beats an unrelated exact-price item");
Check(PurchaseMatcher.Attribute(data, 800, null, [], null, [], ["Vendor Helmet"]).What == "Vendor Helmet",
    "full-price title still matches without a discount");
Check(PurchaseMatcher.Attribute(data, 333, null, [], null, [], ["Earned Item"]).Kind == "unlock",
    "purchase attribution checks secondary-track fees");
Check(!PurchaseMatcher.Attribute(data, 1000, null, [], null, [], [ap.Name], limited: true).What.Contains(ap.Name),
    "Limited excludes ammo whose type appears only in its name");

var vehicleModel = new Weapon { Id = tank.Id, Slug = tank.Slug, Name = tank.Name, Price = 16000,
    Sub = "Other", Damage = 50, Rpm = 600, InVendor = true };
data.Weapons.Add(vehicleModel);
Check(!PurchaseMatcher.Attribute(data, 16000, vehicleModel, [], null, [], [tank.Name], limited: true).What.Contains(tank.Name),
    "Limited also filters the current model in purchase attribution");
Check(Builds.BestLoadouts(data, new() { Budget = 20000, WeaponClass = "Other", LimitedMode = true }).Count == 0 &&
    Builds.BestLoadouts(data, new() { Budget = 20000, WeaponClass = "Other" }).Count == 1,
    "loadout service enforces Limited on the weapon catalogue");
Check(Builds.BestLoadouts(data, new() { Budget = 20000, WeaponClass = "Other", ArmourLevel = 3, LimitedMode = true }).Count == 0,
    "loadout service rejects armour level 3");

if (args.Contains("--metaforge"))
{
    var raw = GameData.Load(corrections: false);
    var corrected = GameData.Load();
    Check(corrected.PatchBuild == raw.PatchBuild && corrected.BallisticsSeason >= 3, "current MetaForge patch and ballistics are retained");
    foreach (string slug in new[] { "t-72b3", "l2a6" })
    {
        int driver(GameData d) => d.Items.Single(i => i.Slug == slug).Unlock!.Tracks.Single(t => t.Role == "Driver").Level;
        Check(driver(raw) == driver(corrected), $"current MetaForge level for {slug} is retained");
    }
}
Console.WriteLine($"{passed} checks passed");
