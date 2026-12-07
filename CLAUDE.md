# AskMyDocs

Guidance for Claude Code in this repository. The project's conventions are the
ones every contributor follows, in CONTRIBUTING.md:

@CONTRIBUTING.md

## Working with the assistant

- Follow the workflow above: a spec that is `Approved` before code, and for
  each acceptance criterion a test seen failing before the code that passes it.
- Keep changes small and explained: one logical change per commit, with a
  message saying what changed, why, and how it was checked.
- Never weaken a test or an architecture rule to make a change pass; change the
  design instead.
- Changing history or publishing (commits, pushes, rebases, resets), including
  pushing to `main` and pausing its protection, asks for confirmation first.
  Force pushes without a lease, changing other repository settings and reading
  secret files are denied. Both are set in
  [.claude/settings.json](.claude/settings.json); the ruleset on `main` enforces
  the important part on GitHub.
- Personal preferences go in `CLAUDE.local.md` and
  `.claude/settings.local.json`, which are not committed.
