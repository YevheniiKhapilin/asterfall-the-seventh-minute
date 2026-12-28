# Decisions

- Retain the Unity 6 runtime bootstrap. Generated shapes and data let us change the environment while maintaining campaign identifiers and serialized choices.
- Store an immutable record at the guardian. Later interactions may affect characters without changing the route originally taken by the falling city.
- Keep QA probes behind ASTER_QA or UNITY_EDITOR. Rebuild the separate QA player before using probes.
- Use MIT only for original code. Reserve original art, prose, music and generated creative assets. Do not bundle the development environment, service credentials or Unity cache.
- Replace hub corridors and hard map boundaries with continuous traversal. Physical shortcuts can coexist with optional travel facilities.

- The later travel rule supersedes bell travel. H is the only player-directed teleport. Vault and court entries preserve physical traversal.
- The latest pacing target is 50 hours to the guardian and 20 after it. Completion requires actual timed runs.
- The initial housing implementation uses two protected sites per witness. The frame and roof cost three and six timber. The site choice and investment are shared by the party. Killing a resident never reverses earlier decisions.
- Ten short finale rules reuse the existing three progress bits so partially completed saves retain their progress. Account for preexisting arbitrary progress when checking the next signal or clock.
- Animate movement from the rendered body and ground contacts. Animation never moves the rigidbody or deals damage. Combat simulation owns attack timing.
