---
name: agent-planner
description: Converts input into structured execution steps. Use this skill when a task is complex and needs to be broken down into smaller, actionable sub-tasks for parallel or sequential execution.
---

# Agent Planner

## Overview

The Planner is responsible for decomposition. It takes a high-level goal and transforms it into a structured set of execution steps (a plan).

## Responsibilities

- **Decomposition**: Break complex goals into discrete sub-tasks.
- **Dependency Mapping**: Identify which tasks must be completed before others.
- **Resource Allocation**: Suggest which specialized workers should handle which sub-tasks.

## Workflow

1. Receive the classified request and goal.
2. Identify the logical components of the task.
3. Sequence the components into a step-by-step plan.
4. Output the structured execution steps (e.g., as a checklist or DAG).
