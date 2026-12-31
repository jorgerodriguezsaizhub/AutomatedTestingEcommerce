let editor = null;
let currentFlow = "login";
let currentLang = "ts";
const languageButtons = document.querySelectorAll(".lang-btn");
const flowButtons = document.querySelectorAll(".flow-btn");
const fileNameSpan = document.getElementById("filename");

require.config({ paths: { vs: "https://cdnjs.cloudflare.com/ajax/libs/monaco-editor/0.52.2/min/vs" } });
require(["vs/editor/editor.main"], () => {
    editor = monaco.editor.create(document.getElementById("monaco-container"), {
        value: "// Loading...",
        language: "typescript",
        theme: "vs-dark",
        readOnly: true,
        automaticLayout: true
    });
    loadCode();
});

async function loadCode() {
    if (editor == null) return;

    const response = await fetch(`/api/code/${currentFlow}/${currentLang}`);
    if (!response.ok) return;

    const data = await response.json();
    fileNameSpan.textContent = data.fileName;

    let monacoLang = "";
    switch (currentLang) {
        case "ts":
            monacoLang = "typescript";
            break;
        case "cs":
            monacoLang = "csharp";
            break;
        case "js":
            monacoLang = "javascript";
            break;
    }
    editor.setValue(data.code);
    monaco.editor.setModelLanguage(editor.getModel(), monacoLang);
}

flowButtons.forEach(btn => {
    btn.addEventListener("click", () => {
        currentFlow = btn.dataset.flow;
        flowButtons.forEach(b => {
            b.classList.toggle("active", b.dataset.flow === currentFlow);
        });
        
        const allowedLanguages = btn.dataset.availablelangs.split(",");
        updateLanguageButtons(allowedLanguages);

        loadCode();
    })
});

languageButtons.forEach(btn => {
    btn.addEventListener("click", () => {
        currentLang = btn.dataset.lang;
        languageButtons.forEach(b => {
            b.classList.toggle("active", b.dataset.lang === currentLang);
        });

        loadCode();
    })
});

function updateLanguageButtons(allowedLanguages) {
    languageButtons.forEach(langBtn => {
        langBtn.hidden = !allowedLanguages.includes(langBtn.dataset.lang);
    });
    if (!allowedLanguages.includes(currentLang)){
        currentLang = allowedLanguages[0];
        languageButtons.forEach(b => {
            b.classList.toggle("active", b.dataset.lang === currentLang);
        });
    }
}

updateLanguageButtons(["ts", "cs"]);