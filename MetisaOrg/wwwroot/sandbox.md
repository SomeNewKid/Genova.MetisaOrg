---
date: 2026-12-19
image: placeholder
---

# AI agent sandbox

The Metisa sandbox provides a temporary home for an AI agent. It&nbsp;gives the agent access to the resources it needs and limits its access to everything else.

The sandbox uses three Docker networks to separate the agent from the services it uses and to control which requests can leave the sandbox. The diagram below shows how the networks and services fit together.

![The three sandbox networks and the connections between the agent and its sidecars.](/-/images/sandbox-{theme}.png#1024x847)

## Capabilities

An agent uses a [configuration](/configuration) file to declare the capabilities it needs. Metisa then builds the network and starts the containers needed to provide those capabilities.

The containers that accompany the agent's own container are known as sidecars. The diagram shows rather more sidecars than most experiments need.

* **LLM Broker** forwards requests to local or online language models.
* **MCP Server** provides tools and resources using the Model Context Protocol (MCP).
* **OTel** collects OpenTelemetry traces, which help explain what happened during an experiment.
* **Long Memory** allows the agent to store and recall information across experiments.
* **Playw/Chrome** provides a Chromium browser which the agent can control using Playwright.
* **HTTP Server** hosts a website for the agent to test.
* **LLM** runs a local language model.
* **Prompt Guard** checks text for prompt injection and potentially harmful content.
* **Entity Guard** identifies and anonymises personal information.
* **Jina Reader** extracts content from webpages.
* **Code execution** runs Starlark code in a separate container.
* **Docling** converts documents to Markdown and divides them into smaller chunks.
* **Embeddings** converts chunks into vectors, allowing the agent to find passages with similar meanings.
* **Docs** serves the documents made available to the agent.
* **Qdrant** stores and searches vectors.
* **Postgres** stores the agent's long-term memory.
* **Squid Proxy** allows requests to approved internet destinations.
* **HAProxy** allows connections to selected services on the local network.

## Security

Giving an agent a capability raises the question of how much access it needs to exercise that capability.

The sandbox uses several measures to restrict what an agent can&nbsp;do.

* **Network segmentation** separates the agent from the services behind its tools. Proxies restrict access to the internet and the local network.
* **Secrets management** allows sidecars to use credentials, such as API keys and database passwords, without disclosing them to the agent.
* **Authentication** uses short-lived tokens to identify the agent and the services it can access.
* **Container hardening** uses Linux security controls to restrict access to files, system calls, and other processes.
* **Resource limits** restrict the computing resources available to the agent, how long it can run, and how much output it can produce.
* **Content screening** checks selected requests and responses for prompt injection, sensitive information, and potentially harmful content.
* **Security probes** test the restrictions inside the agent's container before the agent starts. If a probe fails, the agent does not run.

When the experiment finishes, Metisa removes the containers and networks. It&nbsp;keeps the agent's output, the experiment logs, and any long-term memories.
