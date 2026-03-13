# Goals — Personal Goal Tracker

A personal goal tracking application for setting, managing, and reflecting on progress toward goals.

## Project Overview

This app helps users define goals, break them into milestones or tasks, track progress, and review outcomes over time.

## Development Commands

> Update this section once a tech stack is chosen.

```bash
# Install dependencies
# <install command here>

# Run the development server / app
# <run command here>

# Run tests
# <test command here>

# Lint / format
# <lint command here>
```

## Architecture

> Fill in as the project takes shape.

- **Data model**: Goals → Milestones → Tasks (hierarchical)
- **Storage**: TBD (local file, SQLite, cloud DB)
- **UI**: TBD (CLI, web, mobile)

## Conventions

- Keep goals and their data separate from UI logic
- Prefer simple, human-readable data formats (JSON, Markdown, SQLite) over complex ones
- Write tests for any business logic (goal completion rules, progress calculations, etc.)
- Commit messages should be clear and in the imperative mood: "Add goal creation flow", not "added goal creation"

## Key Concepts

- **Goal**: A high-level outcome the user wants to achieve, with an optional due date and category
- **Milestone**: An intermediate checkpoint toward a goal
- **Task**: A concrete, actionable step under a milestone
- **Progress**: Calculated from completed tasks/milestones relative to the total

## Notes for Claude

- This is a personal project — prioritize simplicity and clarity over over-engineering
- Avoid adding unnecessary abstractions; prefer straightforward, readable code
- When the stack is decided, update the "Development Commands" section above
