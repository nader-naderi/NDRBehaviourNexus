# NDRBehaviourNexus

A Unity tool for designing game AI with state machine diagrams. Organize behavior into states, actions and transitions, then use layers to separate related decisions. Behavior designs use Unity ScriptableObjects.

## Start with a guard

Try sketching this small example before building a larger graph. The labels below describe a design exercise.

| Current state | Condition | Next state | Action on entry |
| --- | --- | --- | --- |
| Patrol | Target spotted | Pursue | Move toward target |
| Pursue | Target lost | Search | Visit last known position |
| Search | Target spotted | Pursue | Resume tracking |
| Search | Timeout | Patrol | Return to route |

Trace the sequence **spotted → lost → spotted**. The guard should finish in Pursue. Then consider what happens if the timeout and reacquisition occur in the same update. Decide which transition should win before adding more states.

## Open the project

1. Clone the repository and add its root folder in Unity Hub.
2. Use Unity **2020.3.47f1**, the version recorded in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
3. Let Unity import the assets. Explore the state machine editor, event triggers and debugging tools.

## Contributing

Issues and pull requests are welcome. For editor bugs, include the Unity version, the smallest graph that reproduces the problem, the event sequence and the expected and observed states.

Developed by [Nader Naderi](https://github.com/nader-naderi) with contributions welcome from the community. [Contact](mailto:2200stellaris@gmail.com) · [MIT license](LICENSE)
