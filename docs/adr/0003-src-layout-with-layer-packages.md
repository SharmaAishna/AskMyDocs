# 0003 — Use a src layout with one package per layer

**Status:** Accepted
**Date:** 2026-11-16
**Spec:** [006 — Python project setup](../../specs/006-python-project-setup.md)

## Context

The .NET version enforces Clean Architecture with one project per layer
(Domain, Application, Infrastructure, Api) and project references. Python has
no projects inside a package: one installable package holds all the code. The
layout also decides what the tests import: with the code at the repository
root, Python can import the source folder directly, so tests pass even when
the package as installed is broken.

## Decision

Put the code in `src/askmydocs/`, one package installed into the virtual
environment, with one subpackage per layer: `domain`, `application`,
`infrastructure` and `api`. Tests import `askmydocs` as installed.

## Alternatives

- **Flat layout** (`askmydocs/` at the root): one folder less, but tests can
  import the source folder instead of the installed package and hide
  packaging mistakes.
- **One installable package per layer**, like the .NET projects: dependencies
  would then be declared and enforced by packaging, but four `pyproject.toml`
  files and versions to keep in step is too much for one small service.

## Consequences

- Tests check the package as it would be installed.
- Nothing in the layout itself stops a layer importing the wrong one; that
  rule is enforced separately ([0004](0004-enforce-layers-with-import-linter.md)).
- If a layer ever needs to ship on its own (for example a shared domain
  library), it is split into its own package then.
