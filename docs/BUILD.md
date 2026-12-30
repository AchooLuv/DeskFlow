# 构建 VidFlow 安装包

## 依赖

- Windows x64 和 .NET Framework 4.8 或更高版本
- Roslyn C# 编译器（例如 NuGet 的 `Microsoft.Net.Compilers` 3.11），解压到 `.cache\roslyn`
- VLC 3.0.21 win64 便携包，解压到 `.cache\vlc\vlc-3.0.21`
- libwebp 1.6.0 官方 Windows x64 包里的 `dwebp.exe`，放到 `assets\tools\dwebp.exe`
- Inno Setup 6.4.3（NuGet 的 `Tools.InnoSetup`），解压到 `.cache\inno-6`。将 Inno Setup 6.4.3 源码中的 `Files/Languages/Unofficial/ChineseSimplified.isl` 复制到解压后的 `tools\Languages`。

## 构建安装包

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File build-setup.ps1
```

如果已安装 Inno Setup 6.4.3，可以用 `-Iscc` 指定 `ISCC.exe` 的路径，简体中文语言文件放在同目录下的 `Languages` 文件夹中。构建脚本会在系统临时目录编译安装包，根据程序的文件版本生成 `build\release\VidFlow-v<版本号>-Setup.exe`。发布时上传该安装包即可。

安装包直接压缩精简版 VLC 插件和 WebP 解码工具。安装时将它们解压到程序目录的 `runtime`，首次运行无需再释放播放组件，安装也无需联网。

## 开发构建

`build-slim.ps1` 按 `assets\runtime-plugins-slim.txt` 生成用于本地调试的 `build\VidFlow-slim.exe`，播放组件内嵌在程序里。安装包构建时传入 `-ForSetup`，生成独立的 `build\VidFlow-installed.exe` 和 `build\runtime-stage-slim` 供安装器打包。`build.ps1` 可生成内置完整 VLC 运行时的 `build\VidFlow.exe`，用于兼容性调试。
