---
name: multi-agent-orchestrator
description: A multi-agent orchestration system for complex task decomposition, execution, and validation using Gemini 3 Flash Preview. Use this skill when you need to manage complex workflows involving routing, planning, parallel execution, and rigorous review.
---

# Multi-Agent Orchestrator

## Overview

This skill provides a structured framework for orchestrating multiple agent roles to solve complex problems. It follows a DAG (Directed Acyclic Graph) approach to control data flow between specialized agents.

## Agent Roles

For detailed role definitions, see [agent-definitions.md](references/agent-definitions.md).

1. **Router**: Classifies the request.
2. **Planner**: Decomposes the task.
3. **Worker**: Executes sub-tasks.
4. **Reviewer**: Validates output.
5. **Aggregator**: Merges results.

## Workflow

### 1. Routing
Analyze the incoming request to determine which pipeline or specialized workers are needed.
- **Goal**: Identify the domain and complexity.
- **Output**: Routing decision.

### 2. Planning
Break down the request into a set of discrete, actionable steps.
- **Goal**: Create a task graph.
- **Output**: A list of tasks for workers.

### 3. Execution (Parallel)
Dispatch tasks to workers. Multiple workers can run simultaneously if tasks are independent.
- **Goal**: Perform the work.
- **Output**: Raw results from each worker.

### 4. Review
Submit worker outputs for validation.
- **Goal**: Detect bugs, inconsistencies, or security risks.
- **Output**: Pass/Fail with feedback.

### 5. Aggregation
Combine the validated outputs into a final, coherent response.
- **Goal**: Synthesize the solution.
- **Output**: Final structured result.

## Example Usage

**User Request:** "Develop a secure authentication system for a Node.js app."

1. **Router**: Identifies this as a "Security/Backend Development" task.
2. **Planner**: 
   - Task 1: Design database schema for users.
   - Task 2: Implement password hashing logic.
   - Task 3: Create JWT generation and validation middleware.
3. **Workers**: 
   - Worker A handles Task 1 and 2.
   - Worker B handles Task 3.
4. **Reviewer**: Checks for common vulnerabilities (e.g., weak hashing, secret exposure).
5. **Aggregator**: Combines schema, hashing code, and middleware into a complete guide.
