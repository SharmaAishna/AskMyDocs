# Security policy

AskMyDocs is a learning and demonstration project. It runs locally against
Ollama and uses only public documents and synthetic data; it holds no real
customer or personal data.

## Reporting a vulnerability

Please report security problems privately, not in a public issue: use
**Report a vulnerability** on the repository's **Security** tab (GitHub private
vulnerability reporting). Include what you found, how to reproduce it, and
what an attacker could do with it.

You can expect a first reply within a week. Confirmed problems are fixed in a
pull request that links the advisory.

## In scope

- Code in this repository: the API, document loading, and the model clients.
- Prompt injection that makes the assistant ignore its instructions, leak
  other documents, or produce links or content an attacker controls. The
  planned defences are listed under Security in
  [specs/ROADMAP.md](specs/ROADMAP.md) and tested as part of `/ask`.
- Secrets or personal data committed to the repository.

## Out of scope

- Vulnerabilities in Ollama, the models, or third-party packages themselves;
  please report those to their maintainers. Dependabot watches the locked
  dependencies.
- Attacks that need control of the machine running AskMyDocs.
