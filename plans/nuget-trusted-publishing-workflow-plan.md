# NuGet Trusted Publishing workflow

## Phase 1 — Migrate the publish job to OIDC

- Change only `.github/workflows/nuget-publish.yml`. Set `environment: production` on `publish-nuget` to match the NuGet policy. Give the same job `contents: write` (GitHub release) and `id-token: write` (OIDC). Leave top-level permissions, the existing main-branch condition, and the build/test job unchanged.
- Remove the stored `NUGET_API_KEY` precheck. After package validation and immediately before the push, run `NuGet/login@v1` only when the package needs publishing. Use step ID `nuget-login` and `secrets.NUGET_USER` as the `user` input.
- Pass the login step's short-lived `NUGET_API_KEY` output through the push step's environment and quote its use in `--api-key`. Keep the existing source, `--skip-duplicate`, and `--no-symbols`. Remove the exit-code fallback so actual push failures prevent artifact upload and GitHub release creation.
- Leave versioning, the existing NuGet existence-check URLs, and GitHub release configuration unchanged. No commits, pushes, workflow dispatches, or live publishes.

## Verification and acceptance criteria

- Run `git diff --check` and validate workflow syntax with `actionlint` if installed, otherwise use an available YAML parser. Check that `environment: production` and OIDC permissions are scoped to the publish job, as well as the unchanged build/test job, login/push ordering and conditions, credential references, push flags, and downstream failure gating. No new dependencies or repository test files.
- Check the extracted push script with `bash -n` and stub `dotnet` to exit `1` under GitHub Actions-style Bash to confirm the step fails offline.
- The workflow requires no long-lived API key and runs OIDC only in the publish job. A rejected push must fail the job. No .NET build, unit tests, E2E, or live OIDC exchange is needed for the local workflow-only gate.

## Open Questions

- No blocking questions. The user confirmed the NuGet policy's Environment field is `production`.
- Rollout: check the repository's `production` GitHub environment and any deployment protection rules, verify `NUGET_USER` is the NuGet profile username, and verify the NuGet policy names `nuget-publish.yml`. The first new run on `main` validates the live exchange; an old run uses the old configuration. Changing repository settings is out of scope.

## Progress

- Phase 1 implemented in `.github/workflows/nuget-publish.yml`; no test files added. Targeted whitespace and structure checks passed, as did Bash syntax and propagation of a stubbed push failure. Implementer reported that actionlint and local YAML parsers were unavailable.
- Verifier passed workflow structure, whitespace, YAML syntax (using the installed Yarn bundle's parser), and Bash syntax. Reviewer approved the initial diff.
- Security review identified mutable action tags in the OIDC-enabled job. The NuGet login and GitHub release actions are now pinned to the verified commits for their original `v1` and `v2` references. A whole-file assertion initially used the pre-migration baseline; Debugger confirmed no stray workflow changes. Independent exact pin and whitespace checks passed; Reviewer approved the delta and Security Auditor confirmed no outstanding findings.

## Summary

- Completed one phase: `.github/workflows/nuget-publish.yml` now uses NuGet Trusted Publishing in `production`, fails on rejected pushes, and pins the login and GitHub release actions. This plan is the only other changed file.
- Offline workflow structure, YAML/Bash syntax, diff whitespace, exact action pins, and a stubbed push failure passed. `actionlint` was unavailable; .NET lint/build/unit and E2E were skipped for this workflow-only change. Reviewer approved and Security Auditor reported no outstanding findings.
- No commit, push, workflow dispatch, or live publish. Before merging, restrict deployments to `main` for the GitHub `production` environment and confirm its approval settings. Check the first new run on `main` and verify `VeniceAI.SDK` version `2.6.0` on NuGet.org.
- Suggested commit: `ci(nuget): migrate publishing to trusted OIDC`.
