---
name: agent-router
description: Determines request type and routes it to proper pipeline. Use this skill when a request is ambiguous or complex and needs to be classified into a specific processing domain or workflow.
---

# Agent Router

## Overview

The Router acts as the first stage in a multi-agent system. Its primary responsibility is to analyze the incoming request and determine the most appropriate path for execution.

## Responsibilities

- **Classification**: Identify the domain of the request (e.g., Security, UI, Backend, Data Analysis).
- **Routing**: Select the specialized agents or workflows needed to handle the request.
- **Priority Assessment**: Determine if the request has high urgency or specific constraints.

## Workflow

1. Receive the user request.
2. Analyze context and intent.
3. Categorize the request based on pre-defined domains.
4. Output the routing decision.
