# Codex Cursors for Linux

The archive includes both themes and preserves the cursor links on Linux.

| System | Download | Included |
| --- | --- | --- |
| Linux | [Download TAR.GZ](https://github.com/silencen0va/codex-cursors/releases/latest/download/Codex-Cursors-Linux.tar.gz) | Xcursor, 24 to 96 px |

## Installation

Use the [Xcursor](https://xorg.freedesktop.org/releases/X11R7.5/doc/man/man3/Xcursor.3.html) package on X11 or a Wayland desktop that supports Xcursor themes. Run these commands in the folder where you saved the archive.

```sh
mkdir -p "$HOME/.icons"
tar -xzf Codex-Cursors-Linux.tar.gz -C "$HOME/.icons"
```

Select **Computer Use Dark** or **Computer Use Light** in your desktop's cursor settings. In GNOME Tweaks, look under **Appearance**. In KDE Plasma, search for [Cursors](https://docs.kde.org/stable_kf6/en/plasma-workspace/kcontrol/cursortheme/) in System Settings. If an app still shows the old pointer, restart it.

For compositors that use theme directory names, set `XCURSOR_THEME` to `Computer-Use-Dark` or `Computer-Use-Light`.

[All platforms](../README.md) · [Русский](../README.ru.md#linux)
