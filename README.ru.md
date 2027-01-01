# Codex Pulse

[简体中文](./README.md) · [English](./README.en.md) · **Русский**

**Только для Windows 10 и 11 x64.** Вокруг курсора мягко пульсирует синее свечение. При нажатии левой кнопки мыши курсор и свечение уменьшаются, а при отпускании плавно возвращаются к исходному размеру.

![Демонстрация Pulse с графиком изменения размера курсора при щелчке и удержании кнопки](./pulse/docs/pulse.gif)

**[Версия для высокой частоты обновления](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-High-Refresh-Windows-x64.zip)** (17 курсоров, для установки нужен Python) · [Приложение для Windows](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-Windows-x64.zip) · [Автономный просмотр](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-Offline.zip)

На графике показано изменение размера курсора за последние три секунды. Анимация создана по параметрам версии для высокой частоты обновления. Автономный просмотр работает в браузере и не меняет системный курсор.

[Установка и восстановление](./pulse/high-refresh/README.md) · [Сборка из исходного кода](./pulse/README.md#build-from-source)

На основе [Codex Cursors by silencen0va](https://github.com/silencen0va/codex-cursors). Темы для macOS и Linux доступны в исходном проекте. Pulse поддерживает только Windows.

<details>
<summary>Исходные темы Codex Cursors, загрузки и лицензия</summary>

## Исходные темы

Бесплатные курсоры в стиле Computer Use из OpenAI Codex. В каждом архиве есть обе темы — светлая и тёмная.

**[Примерить все 17 курсоров в браузере](https://silencen0va.github.io/codex-cursors/ru/)** &nbsp; · &nbsp; [Скачать для Windows, macOS или Linux](#скачать)

![Чёрные курсоры с белой обводкой на светлом фоне и белые с чёрной обводкой на тёмном. В конце каждого ряда показаны обе анимации.](./previews/Cursor-Preview.png)

[Тёмные курсоры](./previews/Dark-Preview.ru.png) &nbsp; · &nbsp; [Светлые курсоры](./previews/Light-Preview.ru.png)

## Скачать

| Система | Архив | Что внутри | Инструкция |
| --- | --- | --- | --- |
| Windows 10 и 11 | [Скачать ZIP](https://github.com/silencen0va/codex-cursors/releases/latest/download/Codex-Cursors-Windows-10-11.zip) | 17 указателей в каждой теме | [Установка](#windows) |
| Windows 7, 8 и 8.1 | [Скачать ZIP](https://github.com/silencen0va/codex-cursors/releases/latest/download/Codex-Cursors-Windows-7-to-8.1.zip) | 15 указателей в каждой теме | [Установка](#windows) |
| macOS | [Скачать ZIP](https://github.com/silencen0va/codex-cursors/releases/latest/download/Codex-Cursors-macOS.zip) | Mousecape, 1× и 2× | [Установка](#macos) |
| Linux | [Скачать TAR.GZ](https://github.com/silencen0va/codex-cursors/releases/latest/download/Codex-Cursors-Linux.tar.gz) | Xcursor, от 24 до 96 пикселей | [Установка](#linux) |

[Все файлы релиза](https://github.com/silencen0va/codex-cursors/releases/latest)

## Лицензия

[Лицензия Codex Cursors](./LICENSE) распространяется на изображения курсоров, анимации, архивы с темами и собственный код сайта. Использовать и менять их можно без согласования. При распространении оригинала или изменённой версии укажите **Codex Cursors by silencen0va**. Достаточно сохранить файл `LICENSE.txt` из архива.

Распространять курсоры можно бесплатно, в том числе в составе бесплатных приложений. Продавать их отдельно, включать в платные приложения, сборники или подписки нельзя.

Теперь обе версии, v1.0.0 и v1.0.1, распространяются на этих условиях. Если вы получили копию по MIT-0, вы сохраняете права, которые давала эта лицензия.

Для шрифта Inter на сайте действует [SIL Open Font License 1.1](./docs/assets/Inter-LICENSE.txt).

## Windows

1. Распакуйте архив целиком. Для чёрных курсоров откройте папку со словом **Dark** в названии, для белых выберите **Light**. В версиях для Windows 7, 8 и 8.1 к названию добавлено `Legacy`.
2. Щёлкните правой кнопкой мыши по `Install.inf` и выберите **Установить**. Если в Windows 11 этого пункта нет, сначала нажмите **Показать дополнительные параметры**.
3. Нажмите <kbd>Win</kbd> + <kbd>R</kbd>, введите `main.cpl` и нажмите <kbd>Enter</kbd>.
4. На вкладке **Указатели** выберите название установленной схемы в списке **Схема** и нажмите **Применить**.

Чтобы установить обе схемы, повторите второй шаг в другой папке. Переключаться между ними и возвращать прежние курсоры можно на вкладке **Указатели**.

## macOS

1. Установите [Mousecape](https://github.com/alexzielenski/Mousecape/releases) или совместимую сборку для вашего Mac.
2. Распакуйте ZIP и откройте в Mousecape файл `Computer Use Dark.cape` или `Computer Use Light.cape`.
3. В библиотеке Mousecape щёлкните правой кнопкой по добавленной теме и выберите **Apply**.

В темы включены [дополнительные имена указателей для macOS 26](https://github.com/alexzielenski/Mousecape/issues/287). Поддержка зависит от версии macOS и сборки Mousecape. Некоторые приложения используют собственные курсоры.

## Linux

Пакет подходит для X11 и тех окружений Wayland, которые поддерживают темы [Xcursor](https://xorg.freedesktop.org/releases/X11R7.5/doc/man/man3/Xcursor.3.html). Откройте терминал в папке со скачанным архивом и выполните команды.

```sh
mkdir -p "$HOME/.icons"
tar -xzf Codex-Cursors-Linux.tar.gz -C "$HOME/.icons"
```

В настройках курсоров выберите **Computer Use Dark** или **Computer Use Light**. В GNOME Tweaks откройте раздел **Внешний вид**. В KDE Plasma найдите [Курсоры](https://docs.kde.org/stable_kf6/en/plasma-workspace/kcontrol/cursortheme/) в параметрах системы. Если в отдельном приложении остался прежний курсор, перезапустите его.

Если ваше окружение берёт название темы из переменной `XCURSOR_THEME`, укажите `Computer-Use-Dark` или `Computer-Use-Light`.

## Проверка совместимости

В Windows 11 проверены указатели и кадры анимаций из обоих пакетов Windows. Для macOS и Linux проверены структура файлов и кадры. Установку на этих системах и на предыдущих версиях Windows ещё предстоит проверить.

</details>
