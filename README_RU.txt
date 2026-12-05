REBORN DEFENDER 2.0 BETA — ПРОТОТИП ИНТЕГРАЦИИ CLAMAV

Это графическая оболочка, которая запускает clamscan.exe из установленного ClamAV.
Сам ClamAV в ZIP НЕ включён. Скачивай движок только с официального сайта:
https://www.clamav.net/downloads

Официальная FAQ ClamAV указывает поддержку Windows 7 x86/x64:
https://docs.clamav.net/faq/faq-win32.html

Порядок:
1. Установи ClamAV из официального источника на тестовом компьютере Windows.
2. Обнови антивирусные базы штатным механизмом ClamAV (FreshClam).
3. Запусти RebornDefender.exe.
4. Нажми «Выбрать clamscan.exe» и укажи файл из папки ClamAV.
5. Нажми «Проверить движок», затем выбери папку для проверки.

Сборка оболочки:
Visual Studio на Windows, .NET Framework 4.8 Developer Pack, компонент .NET desktop development.
Открой RebornDefender.csproj, Release / Any CPU, Build Solution.
GitHub Actions можно настроить на Windows runner с MSBuild.

ОГРАНИЧЕНИЯ:
- Это сканирование по запросу, не постоянная защита в реальном времени.
- Не удаляет и не изолирует обнаруженные файлы.
- Код 0 = обнаружений нет; 1 = есть обнаружения; 2 = ошибка сканирования.
- Отсутствие обнаружений не гарантирует безопасность.
- Не запускай неизвестные файлы и не отключай другие средства защиты.
