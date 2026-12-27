# Decisions

- Retain the Unity 6 runtime bootstrap. Generated shapes and data let us change the environment while maintaining campaign identifiers and serialized choices.
- Store an immutable record at the guardian. Later interactions may affect characters without changing the route originally taken by the falling city.
- Keep QA probes behind ASTER_QA or UNITY_EDITOR. Rebuild the separate QA player before using probes.
- Use MIT only for original code. Reserve original art, prose, music and generated creative assets. Do not bundle the development environment, service credentials or Unity cache.
- Replace hub corridors and hard map boundaries with continuous traversal. Physical shortcuts can coexist with optional travel facilities.
