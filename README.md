# FlappyClone_Dundukov
Автор: Dundukov Nikita. Практическая работа №3. Unity 6, Android.

## Запуск
1. Распакуйте архив в путь без кириллицы. В Unity Hub установите Unity 6 (6000.0 LTS) с Android Build Support, SDK, NDK и OpenJDK.
2. Add → Add project from disk → выберите папку FlappyClone_Dundukov. Дождитесь импорта. Сцена и префаб создаются автоматически редакторским скриптом. Если нет — Flappy Clone → Generate scene.
3. В Project Settings → Player → Active Input Handling выберите Input Manager (Old) или Both, если требуется; перезапустите редактор. Откройте Assets/Scenes/Flappy.unity. В Game View выберите 9:16. Play. Нажимайте мышь или Space; на Android — тап.
4. File → Build Profiles → Android → Switch Platform. Затем Flappy Clone → Build Android APK. Файл появится в Builds/FlappyClone_Dundukov.apk. Установите на телефон и проверьте.
5. Для Git: git init; git add .; git commit -m "Flappy Clone". Создайте удалённый репозиторий и отправьте проект. Не исключайте .meta после импорта.

## Проверки перед сдачей
- Прыжок, падение, столкновение с трубой и землёй, остановка мира.
- Одно очко за пару, повторное использование труб, перезапуск, сохранение рекорда.
- Запись реального геймплея 15–20 секунд и скриншот Game Over на Android.

## Ограничения
Unity не запускался в среде подготовки архива. Сцена и prefab генерируются при первом импорте. APK, тест на устройстве, видео и скриншот не предоставлены. UI использует встроенный Unity UI Text вместо TextMeshPro для минимизации зависимостей. Звуки и вибрация не включены (индивидуальный вариант).
