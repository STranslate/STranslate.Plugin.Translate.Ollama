namespace STranslate.Plugin.Translate.Ollama;

public class Settings
{
    public string ApiKey { get; set; } = string.Empty;
    public string Url { get; set; } = "http://localhost:11434";
    public string Model { get; set; } = "qwen3.5";
    public List<string> Models { get; set; } =
    [
        "qwen3.5",
        "minimax-m2.5:cloud",
        "glm-5:cloud"
    ];
    public bool Stream { get; set; } = true;
    /// <summary>
    /// https://docs.ollama.com/capabilities/thinking#thinking
    /// </summary>
    public bool Think { get; set; } = false;

    public List<Prompt> Prompts { get; set; } =
    [
        new("翻译",
        [
            new PromptItem("system", "You are a professional, authentic translation engine. You only return the translated text, without any explanations."),
            new PromptItem("user", "Please translate  into $target (avoid explaining the original text):\r\n\r\n$content"),
        ], true),
        new("润色",
        [
            new PromptItem("system", "You are a professional, authentic text polishing engine. You only return the polished text, without any explanations."),
            new PromptItem("user", "Please polish the following text in $source (avoid explaining the original text):\r\n\r\n$content"),
        ]),
        new("总结",
        [
            new PromptItem("system", "You are a professional, authentic text summarization engine. You only return the summarized text, without any explanations."),
            new PromptItem("user", "Please summarize the following text in $source (avoid explaining the original text):\r\n\r\n$content"),
        ]),
    ];
}