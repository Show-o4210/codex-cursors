# Codex Cursors

**English** &nbsp; · &nbsp; [Русский](./README.ru.md)

Light and dark cursor themes for Windows, macOS and Linux, inspired by Computer Use. Each download includes both colors.

![Black cursors with white outlines on a light background and white cursors with black outlines on a dark background. The last two cursors in each row show the working and busy animations.](./Cursor-Preview.png)

[Dark preview](./Dark-Preview.png) &nbsp; · &nbsp; [Light preview](./Light-Preview.png)

## Downloads

| Platform | Package | Download |
| --- | --- | --- |
| Windows 10 and 11 | 17 pointers per scheme, including Location and Person | [Windows ZIP](https://github.com/silencen0va/codex-cursors/raw/refs/heads/main/downloads/Codex-Cursors-Windows.zip) |
| Windows 7, 8 and 8.1 | 15 pointers per scheme at 32, 48 and 64 px | [Windows Legacy ZIP](https://github.com/silencen0va/codex-cursors/raw/refs/heads/main/downloads/Codex-Cursors-Windows-Legacy.zip) |
| macOS | Two Mousecape themes at 1× and 2× | [macOS ZIP](https://github.com/silencen0va/codex-cursors/raw/refs/heads/main/downloads/Codex-Cursors-macOS.zip) |
| Linux | Xcursor themes in eight sizes from 24 to 96 px | [Linux TAR.GZ](https://github.com/silencen0va/codex-cursors/raw/refs/heads/main/downloads/Codex-Cursors-Linux.tar.gz) |

## Windows

1. Extract the entire ZIP. Open the **Dark** folder for black cursors or **Light** for white cursors. The Windows 7, 8 and 8.1 folders also have `Legacy` in their names.
2. Right-click `Install.inf` and choose **Install**. On Windows 11, you may need to select **Show more options** first.
3. Press <kbd>Win</kbd> + <kbd>R</kbd>, type `main.cpl` and press <kbd>Enter</kbd>.
4. Open the **Pointers** tab. Choose the scheme you installed from the **Scheme** list and click **Apply**.

To install both schemes, repeat step 2 in the other folder. You can switch between them or restore your previous scheme on the **Pointers** tab.

## macOS

1. Install [Mousecape](https://github.com/alexzielenski/Mousecape/releases) or a compatible version for your Mac.
2. Extract the ZIP and open `Computer Use Dark.cape` or `Computer Use Light.cape` with Mousecape.
3. In the Mousecape library, right-click the imported theme and choose **Apply**.

The themes include [additional cursor names for macOS 26](https://github.com/alexzielenski/Mousecape/issues/287). Support depends on the Mousecape build and macOS version. Some apps draw their own pointers.

## Linux

Use the [Xcursor](https://xorg.freedesktop.org/releases/X11R7.5/doc/man/man3/Xcursor.3.html) package on X11 or a Wayland desktop that supports Xcursor themes. Run these commands in the folder where you saved the archive.

```sh
mkdir -p "$HOME/.icons"
tar -xzf Codex-Cursors-Linux.tar.gz -C "$HOME/.icons"
```

Select **Computer Use Dark** or **Computer Use Light** in your desktop's cursor settings. In GNOME Tweaks, look under **Appearance**. In KDE Plasma, search for [Cursors](https://docs.kde.org/stable_kf6/en/plasma-workspace/kcontrol/cursortheme/) in System Settings. If an app still shows the old pointer, restart it.

For compositors that use theme directory names, set `XCURSOR_THEME` to `Computer-Use-Dark` or `Computer-Use-Light`.

### Compatibility checks

Windows 11 loaded the cursors and rendered the animation frames in both Windows packages. The macOS and Linux packages passed file and frame checks. Installation on those systems and on earlier Windows versions still needs testing.
