---
date: 2026-12-19
image: placeholder
---

# AI agent harness

The Metisa harness manages the conversation between an AI agent and a language model. It&nbsp;gathers the information the model needs, runs the tools the model requests, and returns the results to the model.

This cycle continues until the model produces a final response. Along the way, the harness applies guardrails to check what goes into and comes out of the model and its tools.

![The agentic loop, showing where the harness applies guardrails and executes tools.](/-/images/harness-{theme}.png#512x661)

## The agentic loop

A language model may need more information before it can answer a question. It&nbsp;can request that a tool be run, examine the result, and decide what to do next. This cycle is known as the agentic loop.

* **User input** provides the agent with a question or a task.
* **Build model context** brings together the agent's instructions, the conversation so far, and the results of earlier tool calls. It can also include memories recalled from previous conversations.
* **Language model** examines the context and produces a response, which may include requests to run one or more tools.
* **Tool call?** determines whether the harness needs to run any tools or can return a final response.
* **Execute tool** checks the arguments supplied by the model and runs the requested tool.
* **Record results** adds the tool calls and their results to the conversation, ready for the next trip around the loop.
* **Final response** returns the model's answer to the application.

The harness places a limit on the number of times it will consult the model during a&nbsp;run.

## Tools and skills

A tool gives an agent the ability to do something. A skill provides instructions on how to go about&nbsp;it.

The Metisa harness supports two types of tools.

* **Local tools** are Python functions that run within the agent's own process.
* **MCP tools** are provided by a server using the Model Context Protocol (MCP). The server can run in a separate container in the sandbox.

A skill consists of a set of instructions written in Markdown, optionally accompanied by reference documents and scripts.

The harness initially provides the model with the name and description of each available skill. The model can then request the instructions for a particular skill, consult its reference documents, and ask the harness to run its scripts.

This approach is known as progressive disclosure. It&nbsp;leaves more room in the model's context for the task at hand.

## Guardrails

There are several points in the agentic loop at which it makes sense to check what the agent is doing. Metisa allows a developer to introduce guardrails at six of these points.

* **Input guardrails** check the user's question or instructions before the run begins.
* **Pre-model guardrails** check the context before the harness sends it to the model.
* **Post-model guardrails** check the model's response, including any requests to run tools.
* **Pre-tool guardrails** check the arguments supplied to a tool before it runs.
* **Post-tool guardrails** check the result of a tool before the harness adds it to the conversation.
* **Output guardrails** check the final response before the harness returns it to the application.

A guardrail can accept the information it receives, modify it, or stop the run.

The guardrails and the [sandbox](/sandbox) complement each other. A&nbsp;guardrail can prevent an agent from requesting a particular webpage. The sandbox can prevent the agent from reaching the website in the first place.
