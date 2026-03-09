# STranslate Ollama 翻译插件

基于 [Ollama](https://ollama.com/) 本地大模型的 STranslate 翻译插件。

## 📦 安装

1. 下载最新的 `.spkg` 文件（在 [Releases](https://github.com/STranslate/STranslate.Plugin.Translate.Ollama/releases) 页面）
2. 在 STranslate 中进入 **设置** → **插件** → **安装插件**
3. 选择下载的 `.spkg` 文件并重启 STranslate

## 前置条件

需要本地安装并运行 [Ollama](https://ollama.com/)，并拉取所需模型：

```bash
ollama pull qwen3.5
```

### 提示词模板

支持自定义提示词，内置：
- **翻译** - 专业翻译引擎
- **润色** - 文本润色优化
- **总结** - 文本摘要生成

提示词变量：`$source`（源语言）、`$target`（目标语言）、`$content`（待翻译文本）

## 📄 许可证

[MIT](LICENSE)

---

**Made with ❤️ by [zggsong](https://github.com/zggsong)**
