<template>
  <div class="editor-container">
    <div ref="editorRef" class="editor"></div>
  </div>
</template>

<script setup lang="ts">
import * as monaco from 'monaco-editor'
import { onMounted, ref } from 'vue'
import type { QEditorConfiguration } from './scripts/types'

const editorRef = ref<HTMLElement>()

let editor: monaco.editor.IStandaloneCodeEditor

onMounted(() => {
  window.chrome.webview.addEventListener('message', e => {
    const config = e.data as QEditorConfiguration
    console.log('Received config:', config)

    if (editor) {
      editor.dispose()
    }

    editor = monaco.editor.create(editorRef.value!, {
      value: config.value,
      language: config.language,
      automaticLayout: true,
      readOnly: config.readOnly,
      theme: config.theme,
      fontSize: config.fontSize,

      minimap: {
        enabled: config.minimapEnabled
      },
      tabSize: config.tabSize,
      formatOnPaste: true,
      formatOnType: true,
      insertSpaces: true,

      detectIndentation: false
    })

    // 初始化完成后通知 WPF
    window.chrome.webview.postMessage({
      type: 'EditorReady'
    })
  })



    // 暴露给 WPF
    ; (window as any).qEditor = {
      updateConfig: (config: QEditorConfiguration) => {
        editor.updateOptions(config)
      },

      getContext: () => {
        return editor.getValue()
      },

      setContent: (v: string) => {
        editor.setValue(v)
      },

      format: async () => {
        const action = editor.getAction('editor.action.formatDocument')
        if (action) {
          await action.run()
        }
      }
    }

  monaco.editor.onDidChangeMarkers(() => {

    if (!editor)
      return

    const model = editor.getModel()

    if (!model)
      return

    const markers = monaco.editor.getModelMarkers({

      resource: model.uri
    })

    const errors = markers.map(x => ({

      message: x.message,

      line: x.startLineNumber,

      column: x.startColumn,

      severity: x.severity
    }))

    window.chrome.webview.postMessage({

      type: 'Markers',
      data: errors
    })

  })
})

</script>


<style>
html,
body,
#app,
.editor-container,
.editor {
  width: 100%;
  height: 100%;
  margin: 0;
}
</style>
