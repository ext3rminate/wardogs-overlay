# Changelog

## English

### 1.3.1 — 2026-12-01

- Apply missing Season 3 corrections to mixed MetaForge data while preserving newer values and patch notes.
- Use all unlock tracks and their fees in filters, Progression, Goal and purchase attribution.
- Keep Limited mode in sync across pages and enforce its catalogue restrictions in Budget loadout and purchase attribution.
- Recognize discounted purchases by name or icon when their price also matches another product.

### 1.3.0 — 2026-11-12

Season 3 (game update 0.3.0).

- Until MetaForge publishes Season 3 data, the overlay applies what the official patch notes state as numbers on top of the Season 2 data: parachute, Wolf-110 [M2 Browning], Kodiak [M249], AH-6M and Havoc prices; Molotov ($12,500, Assault 8), C4 (Assault 5), Large Hammer (Support 14), Verba (Support 8), AMR 50 (Recon 41) and tank (Driver 35/50, WARDOG 200) unlocks; item weights; assault rifle and LMG torso damage (upper +13%, middle and lower +3%); 50% faster bow arrows; the Infrared Range Finder is no longer sold. Each correction applies only while the data still has the old value, so they switch off by themselves once MetaForge updates. The Patch page lists them as "Season 3 · from the official patch notes".
- Multi-track unlocks: an item can unlock in several role tracks. "Unlocked only", Budget loadout, Progression (the item appears in every track) and Goal (the nearest track at your levels) take this into account, and MetaForge data in the new format is read as well. Armour, backpacks, vests and parachutes ("S3: role tracks too") and HP/AP ammo ("S3: moved") are marked where the notes give no exact levels.
- Limited mode: a toggle on the main window, the Combat page and Budget loadout. Shots to kill use standard rounds only and armour up to level 2; HP/AP and level 3–4 armour are shown as not sold; purchases are not matched to items Limited mode doesn't sell.
- Vendor discounts (the new catch-up discount and the losing-faction discount): a purchase cheaper than the catalogue price (up to half off) is recognized by the item name on screen or the picture above the price tag, and shown as "(20% off)".
- The Combat page warns that Season 3 DMR damage and TCX-SPR recoil changes have no published numbers yet, so those figures are still from Season 2.

### 1.2.2 — 2026-11-08

- Fixed absurd session totals (millions earned and spent): the top-right corner sometimes shows another number (session earnings — balance minus the balance at login) alternating with the balance, and both were recorded. Corner readings are now accepted only near the current balance; a new level is accepted after it holds for 90 seconds.
- Temporary outliers are removed from the history — readings after which the balance returns to its previous level (the other counter, a misread digit) — together with the spending recorded at those moments. Existing history is cleaned once on start; real purchases stay.

### 1.2.1 — 2026-11-08

- Money is tracked in real time: every 2 seconds the overlay reads the balance in the top-right corner — the money plaque during a match and the vendor's balance — so every income and every spend is recorded, not only vendor visits. A drop equal to the loadout cost shown at the vendor (the amount left of the balance) is recorded as a loadout purchase with the build it contained.
- The balance is also read on every vendor screen (weapons, gear, garage and so on), not only in the attachments menu.
- A misread balance no longer breaks a session: a reading that lost a digit group (for example $304 instead of $304 060) is replaced by the full number, and "Б" read instead of "6" is understood.
- The vendor's top tab bar ("… AMMO · MAGAZINES · MODULES …" in the garage) is no longer mistaken for the attachments menu.
- "Where the money went" names what was bought: the whole vendor catalogue is matched by exact price or unlock cost, then the item whose name is on screen wins; if the screen shows a price tag for exactly the amount spent, the picture above it is matched against item icons (icons of everything the vendor sells are downloaded once). Ammo packs are counted for the current weapon. A match found only by price is marked "probably", several matches are listed.

### 1.2.0 — 2026-11-07

- Game data refreshes automatically from MetaForge at startup (if not checked within an hour) and every 6 hours, and is swapped in without a restart. When a new game patch appears, the main window shows a banner and the tray shows a notification.
- New "Combat: damage & TTK" page: shots and time to kill by hit zone, body armour, helmet, distance and ammo type (FMJ/HP/AP), with damage per hit, magazine cost, ammo unlock and a recommendation on which ammo to buy. The model matches MetaForge's calculator, including range falloff and bullet travel time.
- The panel shows shots to kill against the chosen enemy armour and distance (chest, head, best ammo), and the life cost — the build plus your armour and helmet — with how many rebuys your balance covers (red below three). Both are set on the main window.
- Economy page: "Where the money went" — purchases detected from vendor balance drops and attributed by exact price or unlock cost (otherwise ammo, armour or gear), with totals by kind; "Goal" — pick any item with an unlock cost to see how much is missing and how long to play at your average rate, plus the role level it needs.
- The life-cost line on the panel shows payback time: minutes of play at your average income to earn the build back.
- Fixed empty space under page headers in the database window.
- Progression: career and every class have their own saved level (they level up separately); previously one level was shared by all roles and not saved.
- Budget loadout and the panel's best build suggest only weapons, attachments and armour unlocked at your role levels ("Unlocked only", on by default; roles you have not set count as level 1, exactly as Progression shows them; the panel filters only once levels are set); locked armour is reported explicitly.
- Fixed the clipped quick-budget buttons on the Budget loadout page.
- Fixed the M4 (and so its attachments) not being recognized: a small icon margin is accepted when the digits read in the weapon label match ("M4" read as "г,Л4"), and frames from other tabs no longer reset the two-frame confirmation.
- Purchases are recorded on every vendor balance drop, not only within one attachments-menu visit, and are matched by exact price or unlock cost — unlocks now have their own group. Shooting-range purchases are free and not recorded.
- First-run window: app language, a game check (found, windowed or full screen) and text recognition languages, and how to use the overlay; reopen it with "Help & game check".
- "Report a problem" (main window and tray): builds a zip with the log (user folder paths hidden), settings, system info and recent debug snapshots, opens its folder and a prefilled GitHub issue. Nothing is sent automatically.
- If screen capture stays black for about 20 seconds (exclusive fullscreen), the main window and a tray notification ask to switch the game to Borderless windowed.
- Hotkeys taken by another program are listed under In-game keys and in the log.
- If the app folder is read-only (for example, Program Files), settings, data, log and snapshots move to %LOCALAPPDATA%\WardogsOverlay automatically, together with existing settings and data.
- Shotgun and time-to-kill estimates across the app now use the same armour model (per-tier reduction, ammo penetration and armour rules).
- Patch page: official developer posts from Steam since the previous patch, a "My weapons" filter (weapons the overlay has recognized and their attachments), removed items, the game build number, and every change per item (previously cut at six).

### 1.1.1 — 2026-11-07

- The game menu is recognized in both the English and the Russian game interface. Windows no longer needs the Russian language installed: without it, Russian labels are matched by letter shapes as read by the English OCR engine.
- English UI details: "ATTC." and "AMMO" buttons, "ATTACHMENTS" header (or its usual position if unreadable), and balances like "$12,500".

### 1.1.0 — 2026-11-06

- Update check from GitHub Releases at startup and every 6 hours, with an update banner (Update, What's new, Skip this version) and an "Update automatically" toggle on the main window. Downloads are verified with SHA256SUMS.txt; automatic installs wait until the game is in the background.
- Shooting-range balance ($10 000) no longer counts as income; balance jumps are treated as a new baseline, and earnings per minute skip them.
- Balance reading tolerates OCR look-alike letters and a detached "$", and returns nothing instead of a value 1000x too small.
- When a game tooltip covers attachment cells, the overlay keeps the previous result instead of showing unknown attachments; a changed build is shown only after two matching frames.
- "Start minimized to tray" works again.
- The app no longer exits when offline if some icons or the patch log are missing; downloaded data is validated before replacing the cache, and icon and settings/economy files are written atomically.
- Fixed a control leak on the Patch and Budget loadout pages.
- Shotgun damage counts all pellets and the buckshot armour penalty.
- A canted sight no longer overrides the main sight's zoom; very large budgets no longer slow down the planner.
- Weapon detection by icon needs a clear margin or two matching frames; price matches are checked against the icon.
- Settings values are validated on load; a corrupt settings or economy file is kept as `.corrupt` instead of being overwritten.
- `--test --self-check` runs logic checks without the game.

### 1.0.0 — 2026-10-29

- Initial release of Wardogs Overlay.
- Weapon and attachment stats, slot options, and build comparison.
- Budget build planner, item database, unlock progression, session economy, and game patch history.
- English and Russian interface, hotkeys, and overlay settings.
- Fixed Windows DPI scaling, enlarged fonts and table rows, and corrected clipped labels.
- Automated builds and release publishing through GitHub Actions.

---

## Русский

### 1.3.1 — 2026-12-01

- Недостающие поправки Сезона 3 применяются к смешанным данным MetaForge с сохранением более свежих значений и журнала патча.
- Фильтры, «Прогресс», «Цель» и распознавание покупок учитывают все ветки и стоимость открытия в каждой из них.
- Переключатель Limited синхронизирован между разделами. Подбор и распознавание покупок учитывают ограничения каталога.
- Покупка со скидкой распознаётся по названию или иконке, даже если потраченная сумма совпала с ценой другого товара.

### 1.3.0 — 2026-11-12

Сезон 3 (обновление игры 0.3.0).

- Пока MetaForge не выложил данные Сезона 3, оверлей применяет поверх базы Сезона 2 то, что в официальных заметках к патчу названо числами: цены парашютов, Wolf-110 [M2 Browning], Kodiak [M249], AH-6M и Havoc; открытие коктейля Молотова ($12 500, штурмовик 8), C4 (штурмовик 5), большого молота (поддержка 14), «Вербы» (поддержка 8), AMR 50 (разведчик 41) и танков (водитель 35/50, карьера 200); веса предметов; урон штурмовых винтовок и пулемётов по торсу (верх +13%, середина и низ +3%); стрелы лука на 50% быстрее; ИК-дальномер больше не продаётся. Каждая поправка применяется, только пока в данных прежнее значение, поэтому после обновления MetaForge они отключатся сами. В разделе «Патч» они видны как «Season 3 · по официальным заметкам».
- Открытие в нескольких ветках: предмет может открываться в ветках разных ролей. Это учитывают «Только открытое», «Сборка под бюджет», «Прогресс» (предмет виден в каждой ветке) и «Цель» (ближайшая ветка по твоим уровням); данные MetaForge в новом виде тоже читаются. Броня, рюкзаки, разгрузки и парашюты («S3: и в ветках ролей») и патроны HP/AP («S3: перенесено») помечены там, где точных уровней в заметках нет.
- Режим Limited: переключатель в главном окне, в разделе «Бой» и в «Сборке под бюджет». Выстрелы до убийства считаются только обычными патронами и против брони не выше 2-го уровня; HP/AP и броня 3–4-го уровня показаны как «не продают»; покупки не приписываются тому, чего в Limited нет.
- Скидки продавца (новая догоняющая и для отстающей фракции): покупка дешевле каталожной цены (не больше чем вдвое) узнаётся по названию предмета на экране или картинке над ценником и подписывается «(скидка 20%)».
- В разделе «Бой» предупреждение: изменения урона DMR и отдачи TCX-SPR в Сезоне 3 без опубликованных чисел, поэтому эти цифры пока по Сезону 2.

### 1.2.2 — 2026-11-08

- Исправлены нелепые итоги сессии (миллионы заработано и потрачено): в правом верхнем углу иногда видно другое число (заработок за сессию — баланс минус баланс при входе) вперемешку с балансом, и записывались оба. Теперь показание из угла принимается, только если оно близко к текущему балансу; новый уровень — если держится полторы минуты.
- Из истории убираются временные выбросы — показания, после которых баланс возвращается к прежнему уровню (другой счётчик, неверно прочитанная цифра), вместе с тратами, записанными в эти моменты. Уже записанная история чистится один раз при запуске; настоящие покупки остаются.

### 1.2.1 — 2026-11-08

- Деньги отслеживаются в реальном времени: раз в 2 секунды оверлей читает баланс в правом верхнем углу — плашку денег в бою и баланс у продавца, — поэтому записывается каждый заработок и каждая трата, а не только заходы к продавцу. Падение ровно на стоимость закупа, видную у продавца (сумма слева от баланса), записывается как «закуп комплекта» с составом сборки.
- Баланс также читается на любом экране продавца (пушки, снаряжение, гараж и т. д.), а не только в меню модулей.
- Неверно прочитанный баланс больше не ломает сессию: показание с потерянной группой цифр ($304 вместо $304 060) заменяется полным числом, «Б» вместо «6» понимается.
- Верхний ряд вкладок продавца («… БОЕПРИПАСЫ · МАГАЗИНЫ · МОДУЛИ …» в гараже) больше не принимается за меню модулей.
- «Куда ушли деньги» называет покупку: весь каталог продавца сверяется по точной цене или цене открытия, из совпавших выбирается предмет, чьё название на экране; если на экране виден ценник ровно на потраченную сумму, картинка над ним сравнивается с иконками (иконки всего, что продаётся, скачиваются один раз). Пачки патронов считаются к текущей пушке. Совпадение только по цене помечается «вероятно», несколько — перечисляются.

### 1.2.0 — 2026-11-07

- База сама обновляется с MetaForge при запуске (если не проверялась больше часа) и раз в 6 часов, без перезапуска. Когда выходит новый патч игры, в главном окне появляется баннер, а в трее — уведомление.
- Новая страница «Бой: урон и TTK»: выстрелы и время до убийства по зоне, бронежилету, шлему, дистанции и типу патронов (FMJ/HP/AP), урон за попадание, цена магазина, открытие патронов и совет, какие патроны брать. Модель совпадает с калькулятором MetaForge, включая падение урона с дистанцией и полёт пули.
- На плашке — выстрелы до убийства против выбранной брони и дистанции (грудь, голова, лучший патрон) и цена жизни: сборка с твоей бронёй и шлемом и сколько раз её можно купить на текущий баланс (красным — меньше трёх). Настраивается в главном окне.
- Страница «Экономика»: «Куда ушли деньги» — покупки по падению баланса у продавца с привязкой по точной цене или цене открытия (иначе — патроны, броня или снаряжение) и суммы по видам; «Цель» — выбираешь предмет с ценой открытия и видишь, сколько не хватает, сколько играть при твоём среднем темпе и какой нужен уровень роли.
- В строке цены жизни на плашке — окупаемость: за сколько минут игры при твоём среднем заработке сборка отбивается.
- Исправлено пустое место под заголовками страниц в окне базы.
- «Прогресс»: у карьеры и каждого класса свой сохраняемый уровень (они качаются отдельно); раньше один уровень был общим для всех ролей и не запоминался.
- «Сборка под бюджет» и подбор на плашке предлагают только пушки, обвесы и броню, открытые по твоим уровням ролей («Только открытое», включено по умолчанию; не заданная роль считается 1-м уровнем — ровно как показывает «Прогресс»; плашка фильтрует, только когда уровни заданы); о закрытой броне пишется прямо.
- Исправлены обрезанные кнопки быстрого бюджета на странице «Сборка под бюджет».
- Исправлено: M4 (а значит и её обвесы) не узнавалась — малый отрыв по картинке теперь принимается, если сходятся цифры в подписи («M4» OCR читает как «г,Л4»), а кадры других вкладок больше не сбрасывают подтверждение вторым кадром.
- Покупки записываются при любом падении баланса у продавца, а не только в пределах одного захода в меню модулей, и определяются по точной цене или цене открытия — у открытий своя группа. На стрельбище всё бесплатно, там покупок нет.
- Окно первого запуска: язык программы, проверка игры (найдена, в окне или на весь экран) и языков распознавания текста, как пользоваться; открывается снова по ссылке «Помощь и проверка игры».
- «Сообщить о проблеме» (в главном окне и в трее): архив с журналом (пути с именем пользователя скрыты), настройками, сведениями о системе и последними снимками отладки, открывает папку и заполненную страницу issue на GitHub. Сама программа ничего не отправляет.
- Если снимок экрана около 20 секунд остаётся чёрным (эксклюзивный полноэкранный режим), главное окно и уведомление в трее просят включить в игре «Оконный без рамки».
- Сочетания клавиш, занятые другой программой, показываются в карточке «Клавиши в игре» и пишутся в журнал.
- Если в папку программы нельзя писать (например, Program Files), настройки, база, журнал и снимки сами переезжают в %LOCALAPPDATA%\WardogsOverlay вместе с уже сохранёнными.
- Оценки времени убийства по всей программе (включая дробовики) считаются по одной модели брони: снижение по уровню, пробитие патрона и правила против брони.
- Раздел «Патч»: официальные записи разработчиков в Steam с прошлого патча, фильтр «Мои пушки» (пушки, которые узнавал оверлей, и обвесы к ним), удалённые предметы, номер сборки игры и все изменения предмета (раньше обрезалось до шести).

### 1.1.1 — 2026-11-07

- Меню распознаётся и в английской, и в русской версии игры. Русский язык в Windows больше не нужен: без него русские подписи узнаются по начертанию букв, как их читает английский OCR.
- Английская игра: кнопки «ATTC.» и «AMMO», заголовок «ATTACHMENTS» (или его обычное место, если не прочитался) и баланс вида «$12,500».

### 1.1.0 — 2026-11-06

- Проверка обновлений на GitHub при запуске и раз в 6 часов: баннер «Обновить / Что нового / Пропустить версию» и флаг «Обновлять автоматически» на главной. Скачанный файл сверяется с SHA256SUMS.txt; автоустановка ждёт, пока игра уйдёт в фон.
- Баланс стрельбища ($10 000) больше не считается заработком; скачок баланса — новая точка отсчёта, в темп заработка не входит.
- Баланс читается с учётом похожих на цифры букв и отдельного «$»; при ошибке — «не знаю» вместо суммы в 1000 раз меньше.
- Когда подсказка игры закрывает ячейки, плашка оставляет прежний результат; новый состав сборки показывается после двух одинаковых кадров.
- Снова работает «Запускать свёрнутым в трей».
- Без интернета программа не закрывается из-за недокачанных иконок или журнала патчей; скачанная база проверяется до замены, иконки, настройки и экономика пишутся атомарно.
- Исправлена утечка элементов на страницах «Патч» и «Сборка под бюджет».
- Урон дробовиков учитывает все дробины и штраф дроби по бронежилету.
- Боковой прицел больше не подменяет кратность основного; огромный бюджет не тормозит подбор.
- Пушка по картинке принимается при заметном отрыве или на двух кадрах подряд; совпадение по цене сверяется с картинкой.
- Значения настроек проверяются при загрузке; битые settings.json и economy.json откладываются в `.corrupt`.
- `--test --self-check` — проверки логики без игры.

### 1.0.0 — 2026-10-29

- Первый релиз Wardogs Overlay.
- Характеристики оружия и обвесов, варианты для слота и сравнение сборок.
- Подбор сборки по бюджету, база предметов, прогресс, экономика и журнал патча.
- Русский и английский интерфейс, горячие клавиши и настройки плашки.
- Исправлено DPI-масштабирование; увеличены шрифты и строки таблиц, исправлено обрезание подписей.
- Автоматическая сборка и публикация релизов через GitHub Actions.
