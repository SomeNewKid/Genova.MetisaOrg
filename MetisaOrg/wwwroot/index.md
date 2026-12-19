---
date: 2026-12-03
image: placeholder
---

# AI agent workbench

Metisa is a workbench for experimenting with AI agents. Its&nbsp;purpose is to explore how agents work and how to run them safely.

The [sandbox](/sandbox) provides a controlled environment in which an agent can work. Inside the agent, the [harness](/harness) manages its interactions with the language model and its tools.

![The sandbox surrounds the agent, and the harness operates inside it.](/-/images/workbench-{theme}.png#682x512)

An experiment may need only a few components in its sandbox. The&nbsp;agent declares the capabilities it needs in a [configuration](/configuration) file, and Metisa builds the sandbox accordingly.

Even the Metisa harness is optional. The&nbsp;sandbox can accommodate agents built using other Python frameworks.
