# Rules for working in this repository

- Never push to `main` and never merge a pull request. Work on a branch, and leave the review and the merge to Nev.
- Never open a pull request yourself. Push the branch, and the `Open pull request` workflow opens one as a bot, so that Nev can approve it. Then replace its description.
- Keep each pull request small enough to review in one sitting, and follow the headings in `.github/pull_request_template.md`. Leave the boxes under "Review" empty: they are for Nev.
- Answer review comments in simple English. Nev must be able to explain this code in an interview.
- Run `dotnet test` before pushing. Docker must be running.
