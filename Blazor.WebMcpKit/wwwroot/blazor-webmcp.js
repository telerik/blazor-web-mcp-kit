'use strict';

const toolControllers = new Map();

function getModelContext() {
  return document?.modelContext ?? window?.navigator?.modelContext ?? null;
}

function ensureModelContext() {
  const context = getModelContext();
  if (!context) {
    console.warn(
      '[Blazor.WebMCP] modelContext unavailable. Chrome ≥150 with WebMCP origin trial required.'
    );
  }
  return context;
}

function createMcpResponse(result) {
  return {
    content: [{
      type: 'text',
      text: typeof result === 'string' ? result : JSON.stringify(result)
    }]
  };
}

function createMcpError(toolName, error) {
  console.error(`[Blazor.WebMCP] Tool '${toolName}' failed:`, error);
  return {
    content: [{
      type: 'text',
      text: `Error executing tool '${toolName}': ${error?.message ?? String(error)}`
    }]
  };
}

async function executeToolCallback(toolName, dotNetRef, args) {
  const argsJson = JSON.stringify(args ?? {});
  try {
    const result = await dotNetRef.invokeMethodAsync('InvokeToolAsync', argsJson);
    return createMcpResponse(result);
  } catch (error) {
    return createMcpError(toolName, error);
  }
}

export async function registerTool(toolPayload, dotNetRef) {
  const context = ensureModelContext();
  if (!context) return;

  const { name, description, inputSchema, annotations, exposedTo } = toolPayload;

  toolControllers.get(name)?.abort();

  // AbortController enables clean unregistration via signal
  // https://developer.mozilla.org/en-US/docs/Web/API/AbortController
  const controller = new AbortController();
  toolControllers.set(name, controller);

  context.registerTool({
    name,
    description,
    inputSchema,
    annotations: annotations ?? {},
    execute: (args) => executeToolCallback(name, dotNetRef, args)
  }, {
    signal: controller.signal,
    ...(exposedTo?.length > 0 && { exposedTo })
  });
}

export function unregisterTool(name) {
  const controller = toolControllers.get(name);
  if (controller) {
    controller.abort();
    toolControllers.delete(name);
  }
}
