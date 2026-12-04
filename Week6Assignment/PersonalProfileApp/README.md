# PersonalProfileApp — 6-апта тапсырмасы

## Жоба сипаттамасы

ASP.NET Core MVC веб-қосымшасы студенттерді SQLite дерекқорында сақтайды. Студенттер тізімі сервер жағында аты, тегі және мамандығы бойынша ізделеді, әр бетте бес жазба көрсетіледі. Create/Edit формалары аватарды қауіпсіз қабылдайды, ал Index, Details және Edit беттері суретті немесе аты-жөнінің әріптік белгішесін көрсетеді.

## Талаптар

- .NET 9 SDK.
- EF Core SQLite және Design пакеттері жобаға қосылған.
- PowerShell 5.1 немесе жаңасы.

## Клондау және іске қосу

```powershell
git clone <GitHub-репозиторий-сілтемесі>
Set-Location .\PersonalProfileApp\Week6Assignment\PersonalProfileApp
dotnet restore
dotnet build
dotnet ef database update
dotnet run --project .\PersonalProfileApp.csproj
```

Осы жұмыс кеңістігіндегі жобаның нақты командалары:

```powershell
Set-Location C:\Users\user\Desktop\ka\Week6Assignment\PersonalProfileApp
dotnet restore
dotnet build
dotnet ef database update
dotnet run --project .\PersonalProfileApp.csproj
```

`AddProfileImagePath` миграциясы репозиторийде бар. `dotnet ef migrations add AddProfileImagePath` командасы осы миграцияны алғаш жасаған кезде қолданылды; дайын миграциямен жұмыс істегенде оны қайта қоспай, `dotnet ef database update` орындаңыз.

Егер миграцияны бастапқыда өзіңіз жасауыңыз керек болса, мына команданы `database update` алдында бір рет орындаңыз:

```powershell
dotnet ef migrations add AddProfileImagePath
```

Браузердегі негізгі URL: `http://localhost:5269/Students`.

## Connection string және миграциялар

`appsettings.json` ішіндегі `ConnectionStrings:DefaultConnection` параметрі `Data Source=students.db` мәнін қолданады. SQLite файлы жобаның жұмыс каталогында жасалады. Алғашқы миграцияны қолдану:

```powershell
dotnet ef database update
```

Кейінгі модель өзгерістерін миграцияға түсіру:

```powershell
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

`AddProfileImagePath` миграциясы жаңа дерекқорда Student кестесін, `ProfileImagePath` nullable бағанын және 12 seed студентін жасайды.

## Функциялар

- Аты, тегі және мамандығы бойынша `Trim()` қолданатын іздеу.
- `AsNoTracking`, `CountAsync`, тұрақты `OrderBy(Id)`, `Skip` және `Take` арқылы пагинация.
- Әр бетте 5 студент және бет арасында іздеу мәнін сақтау.
- JPEG/PNG-ге ғана рұқсат, 2 MB шегі, кеңейтім, MIME және magic bytes тексеруі.
- Файл атауын сервер `Guid` арқылы жасайды; бастапқы клиент атауы сақталмайды.
- Create/Edit кезінде антифоржери қорғанысы және multipart шектеулері.
- Edit сәтті аяқталғанда ескі аватар жойылады; сақтау сәтсіз болса жаңа файл тазаланады.
- 12 бастапқы студент.

## Скриншоттар

Скриншот дәлелдері `docs/screenshots/` қалтасында. Базалық 6 көрініс:

| Файл | Мазмұны |
|---|---|
| [page-1.png](docs/screenshots/page-1.png) | Бастапқы тізімнің бірінші беті және бес студент |
| [search-result.png](docs/screenshots/search-result.png) | Іздеу шартынан табылған студенттер |
| [empty-result.png](docs/screenshots/empty-result.png) | Сәйкестік жоқ хабарламасы |
| [page-2.png](docs/screenshots/page-2.png) | Екінші бет және дұрыс реттік нөмір |
| [05-valid-image.png](docs/screenshots/05-valid-image.png) | Профильге жүктелген нақты сурет |
| [valid-image.png](docs/screenshots/valid-image.png) | Профильге жүктелген суреттің балама атауы |
| [06-invalid-extension.png](docs/screenshots/06-invalid-extension.png) | Таңдалған GIF файл; серверге жібермей тұрған форма |
| [invalid-extension.png](docs/screenshots/invalid-extension.png) | Қате кеңейтімнен кейінгі сервер қатесі |

Қосымша тест дәлелдері:

- [10-valid-jpeg.png](docs/screenshots/10-valid-jpeg.png) — JPEG таңдау формасы.
- [10-valid-jpeg-result.png](docs/screenshots/10-valid-jpeg-result.png) — нақты жүктелген JPEG көрсетілген профиль.
- [11-valid-png.png](docs/screenshots/11-valid-png.png) — PNG таңдау формасы.
- [11-valid-png-result.png](docs/screenshots/11-valid-png-result.png) — нақты жүктелген PNG көрсетілген профиль.
- [12-size-limit-selected.png](docs/screenshots/12-size-limit-selected.png) — 2 MB-тан үлкен файл таңдауы.
- [12-size-limit-rejected.png](docs/screenshots/12-size-limit-rejected.png) — өлшем шегінен асқан файлдың серверде қабылданбауы.
- [13-gif-extension.png](docs/screenshots/13-gif-extension.png) — жіберер алдында таңдалған GIF файлы.
- [13-txt-rejected.png](docs/screenshots/13-txt-rejected.png) — TXT файл whitelist арқылы қабылданбайды.
- [14-magic-bytes.png](docs/screenshots/14-magic-bytes.png) — жалған PNG атауы бар жарамсыз мазмұн қабылданбайды.
- [15-edit-before-save.png](docs/screenshots/15-edit-before-save.png) — Edit формасындағы бастапқы аватар және таңдалған жаңа файл.
- [15-edit-result.png](docs/screenshots/15-edit-result.png) — ауыстырудан кейін нақты жүктелген жаңа PNG көрсетілген профиль.
- [search-last-name.png](docs/screenshots/search-last-name.png), [search-specialty.png](docs/screenshots/search-specialty.png), [search-trim.png](docs/screenshots/search-trim.png) — тегі, мамандығы және артық бос орынмен іздеу нәтижелері.

Нақты тест жүргізу қадамдары мен нәтижелер [docs/VERIFICATION.md](docs/VERIFICATION.md) құжатында берілген.

## Қолмен тексеру

`docs/VERIFICATION.md` ішіндегі 15 тестті ретімен орындаңыз. Тест барысында нақты нәтиже мен скриншот жолын белгілеңіз. `.gif`, `.txt`, тым үлкен файл немесе жалған PNG-дің қабылданбауы — күтілетін қауіпсіз мінез-құлық.

## Бақылау тестінің жауаптары

1. Ә — `IFormFile`
2. Ә — `Skip`
3. А — `enctype="multipart/form-data"`
4. Ә — `Take`
5. Ә — беттер ретін тұрақтандыру
6. Ә — жол traversal/қайталану тәуекелі
7. А — `Directory.CreateDirectory`
8. А — бет ауысқанда іздеуді сақтау
9. А — `AsNoTracking`
10. Ә — қатені `ModelState`-ке қосып, форманы қайтару

## Рефлексия

1. Ең маңызды үйренгенім — іздеу, санау және `OrderBy`/`Skip`/`Take` реті серверлік сұрауда бірге дұрыс құрылуы қажет.
2. Ең қиын бөлік — файлды дерекқор өзгерістерімен үйлесімді сақтау: қате жүктеу кезінде жазбаны сақтамау, ал дерекқор қатесінде жаңа файлды тазалау.
3. Келесі жақсартулар — автоматты интеграциялық тесттер қосу, үлкен жобада іздеу өрістеріне индекстерді қарастыру және файлды жалпыға ашық `wwwroot` сыртында авторизацияланған endpoint арқылы беру.

Рефлексияның қосымша теориялық сұрақтары:

- `accept` тек браузер интерфейсіне көмектеседі; сұрауды қолдан өзгертуге болады, сондықтан серверлік кеңейтім, MIME, өлшем және magic bytes тексеруі міндетті.
- `OrderBy` болмаса жазбалардың реті тұрақсыз болып, бет ауысқанда қайталану не өткізіп алу болуы мүмкін.
- `wwwroot` жалпыға қолжетімді болғандықтан жеке суреттерге сәйкес емес; құпия суретті web root-тан тыс сақтап, рұқсатты тексеретін endpoint арқылы беру керек.

## Бір техникалық мәселе және шешімі

Жүктеу кезінде клиент ұсынған файл атауын қолдану жол traversal-ға немесе бұрынғы файлдың үстінен жазылуына мүмкіндік берер еді. Сондықтан файл атауын дискіге жазғанда бастапқы атау пайдаланылмайды. Сервер рұқсат етілген кеңейтімді анықтап, жаңа `Guid` атауын жасайды. Файл өлшемі, кеңейтімі, MIME түрі және magic bytes сақтау алдында тексеріледі. Қате файлда `ModelState` қатесі қайтарылып, студент дерекқорға жазылмайды. Дұрыс JPEG/PNG жүктеу мен теріс сценарийлер қолмен тексеріледі.

## GitHub-қа жіберу

Алдымен өз репозиторийіңіздің `origin` қашықтан басқаруын баптап, тиісті тармақта екеніңізді тексеріңіз:

```powershell
git remote -v
git status --short
git add -A
git commit -m "Add student search pagination and image uploads"
git push origin main
```
