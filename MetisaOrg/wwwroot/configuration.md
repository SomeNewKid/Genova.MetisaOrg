---
date: 2026-12-19
image: placeholder
---

# AI agent configuration

An agent declares what it needs in a configuration file named `metisa.toml`. Metisa reads the file, builds the [sandbox](/sandbox), and deploys only the sidecars needed for the experiment.

Suppose an agent has the task of reading a local website and summarising its content. Here's an abbreviated TOML file for the experiment.

```toml
agent_name = "sample_agent"
capabilities = [
    "network",
    "http_server",
    "playwright_chromium",
    "llm_server",
    "llm_broker",
    "prompt_guard",
    "metisa_harness",
]
dependencies = [
    "playwright",
    "requests",
    ...
]
limits = { max_turns = 10, ... }

[llm_server]
models = [
    { alias="qwen-3-5-small", ... },
]

[llm_broker]
local_models = ["qwen-3-5-small"]
online_models = []
```

The diagram below shows the sandbox that Metisa builds from this TOML file. The faded components are those it can leave out.

![The agent uses Chromium to read pages from the HTTP server. The LLM Broker connects to Prompt Guard and the local model.](/-/images/configuration-{theme}.png#1024x847)

The TOML file is a small example of infrastructure as code. The agent declares the capabilities it needs, and Metisa builds a sandbox which provides only those capabilities.
