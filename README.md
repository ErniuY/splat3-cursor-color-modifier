# Splat3光标修改器 (Splat3 Cursor Color Modifier)

这是一个专为 Padotagi做的《斯普拉遁 3》主题光标，去二次修改颜色的工具，仅window系统可用。

- 以下是 Padotagi的博客地址与[x.com(原twitter.com)](https://x.com/wonno68?s=21)，此工具的开发已经过原作者授权，<span style="color:red">**请勿用于商业行为**</span>。

[![Padotagi 博客](static/padotagi-blog.png)](https://m.blog.naver.com/PostView.naver?blogId=padotagi_blog&logNo=224303443948&proxyReferer=https:%2F%2Ft.co%2F&trackingCode=external)

- 本程序原理是识别并替换光标中的特定颜色，限制很大，只支持Padotagi做的splatoon3代图标，其他图标估计都不支持，进行过测试并成功的图标为以下12类。

![可修改的光标说明图](static/cursor-manual-modifiable.png)

---

## ✨ 核心功能

- **🎨 双色域识别改色**：
  - 自动扫描光标文件（支持 `.ani` 与 `.cur` 格式）。
  - **黄绿色（主色）**：精准捕捉 `#e6fc3a` 等黄绿色调。
  - **蓝紫色（副色/阴影）**：精准捕捉 `#5f3aff` / `#603bff` 等高饱和度蓝紫色，并**完美保留**深色背景/描边（如 `#1e1e54`），避免误伤。

- **💾 规范化输出命名**：
  - 转换后在原文件同级目录下生成新文件，不覆盖原版。
  - 命名格式：`原文件名_#颜色值.ani` 或 `原文件名_#颜色值A_#颜色值B.ani`。

---

## 🚀 使用方法

1. **运行程序**：双击运行 `CursorColorChanger_Lily.exe`。

   ![主界面](static/main-page.png)

2. **导入光标**：将需要修改的 `.ani` 或 `.cur` 文件直接拖入窗口中，或点击 **“浏览...”** 按钮选择文件。
   <span style="color:red">请选择原文件进行修改，已修改过的文件执行程序无效</span>
3. **选择颜色**：
   - 拖入文件后，程序会自动分析并展示对应的颜色修改框（A `#e6fc3a` / B`#5f3aff`）。
   - 在输入框中直接输入 16 进制颜色值（需带 `#`，如 `#ff80c0`），或点击 **“调色板...”** 按钮进行可视化选色。
4. **开始转换**：点击 **“开始转换”** 按钮。
5. **应用光标**：转换成功后，在同级目录下会生成修改后的新光标文件。前往 Windows 的 `控制面板 -> 鼠标 -> 指针` 中应用该光标即可。

   ![Windows 光标设置](static/win-cursor.png)

---

## 🛠️ 开发者指南（手动打包编译）

本项目直接使用 Windows 系统自带的 .NET 编译器即可完成打包。

### 📋 编译前准备

确保项目目录下包含以下两个核心文件：

1. `Program.cs`（C# 源代码）
2. `lily.ico`（程序图标，目前是我的oc头像，<span style="color:#ff80c0">**请勿私自使用或用于商业行为**</span>）

### 💻 编译打包命令

1. 按下 `Win + R` 键，输入 `cmd` 并回车，打开命令提示符。
2. 执行以下命令切换到项目目录：
   ```cmd
   cd /d '你的目录文件绝对路径'
   ```
3. 执行编译命令：
   ```cmd
   C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /win32icon:lily.ico /out:CursorColorChanger_Lily.exe Program.cs
   ```

### ⚠️ 常见编译问题

- **报错：`CS0016: 未能写入输出文件...`**
  - **原因**：之前运行的 `CursorColorChanger_Lily.exe` 窗口还未关闭，导致文件被系统占用，编译器无法覆盖写入。
  - **解决方法**：关闭正在运行的修改器程序，或者在命令行中运行以下命令强制结束进程，然后再重新编译：
    ```cmd
    taskkill /f /im `CursorColorChanger_Lily.`
    ```

---

## 📂 目录结构

```text
splat3-cursor-color-modifier/
├── static                     # 静态文件
├── Program.cs                 # 源代码
├── lily.ico                   # 嵌入程序的 Lily 图标
├── CursorColorChanger_Lily.exe   # 编译生成的独立绿色版可执行程序
└── README.md                  # 本操作文档
```

---
