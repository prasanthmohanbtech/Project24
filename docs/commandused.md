# Project24 — Command Reference

**File:** `docs/commandused.md`  
**Coverage:** Phase 1 through Phase 2.2  
**Environment:** macOS Apple Silicon M5, 16 GB RAM; .NET SDK 10.0.403; Zsh; React/Node.js 24 LTS planned.  
**Workspace:** `~/project/Project24`

This is a reference, not an installation script. Execute commands individually and inspect their results. Commands marked optional, conditional or example should not be executed automatically. Coverage includes commands taught, not a verified shell history. Phase 1 and the initial GitHub push were confirmed; feature branch completion has not yet been confirmed.

## 1. Hardware and operating system

Read-only checks used to select a lightweight local development architecture.

### 1. `uname -m`

```bash
uname -m
```

`-m` prints machine architecture. Expected `arm64` on Apple Silicon.

### 2. `sysctl -n machdep.cpu.brand_string`

```bash
sysctl -n machdep.cpu.brand_string
```

`sysctl` reads system properties; `-n` prints only the value. Expected Apple M5.

### 3. `sysctl -n hw.memsize | awk '{print $1/1073741824 " GiB"}'`

```bash
sysctl -n hw.memsize | awk '{print $1/1073741824 " GiB"}'
```

Pipe `|` sends bytes to awk; `$1` is the first field; dividing by 2^30 converts bytes to GiB. Expected approximately 16 GiB.

### 4. `df -h /`

```bash
df -h /
```

`df` reports filesystem capacity; `-h` uses readable units; `/` selects root filesystem. Available space varies.

### 5. `sw_vers`

```bash
sw_vers
```

Displays macOS product name, version and build.

### 6. `sysctl -n hw.ncpu`

```bash
sysctl -n hw.ncpu
```

Prints logical CPU count.

## 2. Xcode command line tools

Required for common native development tools on macOS.

### 1. `xcode-select -p`

```bash
xcode-select -p
```

Prints active developer tools directory.

### 2. `xcode-select --install`

```bash
xcode-select --install
```

Conditional: opens Apple installation dialog if tools are missing.

### 3. `clang --version`

```bash
clang --version
```

Verifies C/C++ compiler availability.

## 3. Homebrew and shell PATH

Homebrew manages macOS software. PATH is the ordered list of directories searched for executables.

### 1. `brew --version`

```bash
brew --version
```

Verifies Homebrew installation.

### 2. `/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"`

```bash
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
```

Conditional installation from official Homebrew source. `curl -f` fails on HTTP errors, `-s` quiet, `-S` shows errors, `-L` follows redirects. `$()` captures script; bash `-c` executes it. Review official installation instructions before executing downloaded scripts.

### 3. `echo 'eval "$(/opt/homebrew/bin/brew shellenv)"' >> ~/.zprofile`

```bash
echo 'eval "$(/opt/homebrew/bin/brew shellenv)"' >> ~/.zprofile
```

Conditional, only if not already configured. Single quotes preserve literal command; `>>` appends to login shell profile. `brew shellenv` emits environment setup; `eval` executes it.

### 4. `eval "$(/opt/homebrew/bin/brew shellenv)"`

```bash
eval "$(/opt/homebrew/bin/brew shellenv)"
```

Applies Homebrew environment to current shell.

### 5. `source ~/.zprofile`

```bash
source ~/.zprofile
```

Executes login profile in current shell.

### 6. `echo $PATH`

```bash
echo $PATH
```

Displays executable search path.

### 7. `which brew`

```bash
which brew
```

Expected `/opt/homebrew/bin/brew` on native Apple Silicon installation.

### 8. `brew --prefix`

```bash
brew --prefix
```

Prints installation prefix, normally `/opt/homebrew`.

## 4. .NET SDK and troubleshooting

Project24 uses .NET 10. SDK provides CLI, compiler, templates and MSBuild; runtime alone cannot create projects.

### 1. `dotnet --list-sdks`

```bash
dotnet --list-sdks
```

Lists installed SDK versions and paths.

### 2. `dotnet --version`

```bash
dotnet --version
```

Prints selected SDK. Project24 expects 10.0.403 or compatible patch.

### 3. `dotnet --info`

```bash
dotnet --info
```

Displays SDK, runtime, architecture and RID; native Mac RID normally osx-arm64.

### 4. `dotnet --list-runtimes`

```bash
dotnet --list-runtimes
```

Lists installed runtimes; does not prove SDK installation.

### 5. `which -a dotnet`

```bash
which -a dotnet
```

Lists all matching executable paths; useful for conflicting installations.

### 6. `brew install --cask dotnet-sdk`

```bash
brew install --cask dotnet-sdk
```

Optional alternative installer; may install a different major version. Prefer official .NET 10 ARM64 SDK from https://dotnet.microsoft.com/en-us/download/dotnet/10.0.

### 7. `dotnet new list`

```bash
dotnet new list
```

Lists available project templates; verifies SDK CLI functionality.

## 5. Node.js, npm and VS Code

Node runs frontend tooling; npm manages dependencies; npx executes package commands.

### 1. `node --version`

```bash
node --version
```

Checks Node version; target 24.x.

### 2. `npm --version`

```bash
npm --version
```

Checks npm.

### 3. `npx --version`

```bash
npx --version
```

Checks npx.

### 4. `brew install node@24`

```bash
brew install node@24
```

Conditional installation of versioned Node formula.

### 5. `brew --prefix node@24`

```bash
brew --prefix node@24
```

Prints formula location.

### 6. `echo 'export PATH="$(brew --prefix node@24)/bin:$PATH"' >> ~/.zshrc`

```bash
echo 'export PATH="$(brew --prefix node@24)/bin:$PATH"' >> ~/.zshrc
```

Conditional: adds Node bin directory before existing PATH; avoid duplicate entries.

### 7. `source ~/.zshrc`

```bash
source ~/.zshrc
```

Reloads interactive Zsh configuration.

### 8. `code --version`

```bash
code --version
```

Checks VS Code CLI. If missing, use VS Code command palette: Shell Command: Install code command in PATH.

### 9. `code --list-extensions`

```bash
code --list-extensions
```

Lists installed extension IDs.

### 10. `code --install-extension ms-dotnettools.csharp`

```bash
code --install-extension ms-dotnettools.csharp
```

Conditional: C# language tooling.

### 11. `code --install-extension dbaeumer.vscode-eslint`

```bash
code --install-extension dbaeumer.vscode-eslint
```

Installs ESLint integration.

### 12. `code --install-extension esbenp.prettier-vscode`

```bash
code --install-extension esbenp.prettier-vscode
```

Conditional: Prettier formatting integration.

### 13. `code --install-extension humao.rest-client`

```bash
code --install-extension humao.rest-client
```

Installs REST Client for .http files.

### 14. `code --install-extension EditorConfig.EditorConfig`

```bash
code --install-extension EditorConfig.EditorConfig
```

Optional EditorConfig integration.

### 15. `code --list-extensions | grep -E 'dbaeumer.vscode-eslint|humao.rest-client'`

```bash
code --list-extensions | grep -E 'dbaeumer.vscode-eslint|humao.rest-client'
```

`grep -E` matches extended regex; pipe inside quoted regex means OR.

### 16. `code --list-extensions | grep -i editorconfig`

```bash
code --list-extensions | grep -i editorconfig
```

Case-insensitive extension search.

## 6. Git installation and identity

Global settings affect other repositories too. Identity is commit metadata, not authentication.

### 1. `git --version`

```bash
git --version
```

Checks Git installation.

### 2. `which git`

```bash
which git
```

Shows selected Git executable.

### 3. `brew install git`

```bash
brew install git
```

Conditional installation if needed.

### 4. `git config --global user.name "Your Name"`

```bash
git config --global user.name "Your Name"
```

Replace placeholder with author name.

### 5. `git config --global user.email "your-email@example.com"`

```bash
git config --global user.email "your-email@example.com"
```

Replace with verified GitHub email or GitHub noreply address.

### 6. `git config --global init.defaultBranch main`

```bash
git config --global init.defaultBranch main
```

Sets default branch for new repositories.

### 7. `git config --global core.editor "code --wait"`

```bash
git config --global core.editor "code --wait"
```

Uses VS Code for Git messages; waits until editor closes.

### 8. `git config --global core.autocrlf input`

```bash
git config --global core.autocrlf input
```

Normalizes CRLF on staging without automatic CRLF checkout; explicit attributes override relevant settings.

### 9. `git config --global --list`

```bash
git config --global --list
```

Lists global configuration.

### 10. `git config --global --list --show-origin`

```bash
git config --global --list --show-origin
```

Includes source file for settings.

### 11. `cat ~/.gitconfig`

```bash
cat ~/.gitconfig
```

Displays global config; avoid sharing credentials or sensitive values.

### 12. `git config user.name`

```bash
git config user.name
git config user.email
```

Displays effective repository identity.

## 7. Workspace creation

Use the actual lowercase singular project path. Earlier ~/Projects/FlipkartAI examples are superseded.

### 1. `mkdir -p ~/project/Project24`

```bash
mkdir -p ~/project/Project24
```

`mkdir` creates directories; `-p` creates parents and tolerates existing directories.

### 2. `cd ~/project/Project24`

```bash
cd ~/project/Project24
pwd
```

`cd` changes directory; `~` expands to home; `pwd` prints absolute path.

### 3. `git init -b main`

```bash
git init -b main
```

Only if not initialized: creates .git metadata and initial branch name.

### 4. `mkdir -p src/{Gateway,Services,AI,BuildingBlocks,Frontend}`

```bash
mkdir -p src/{Gateway,Services,AI,BuildingBlocks,Frontend}
```

Zsh brace expansion creates five sibling directories.

### 5. `mkdir -p tests infrastructure scripts docs`

```bash
mkdir -p tests infrastructure scripts docs
```

Creates four root directories.

### 6. `find . -maxdepth 2 -type d -not -path './.git*' | sort`

```bash
find . -maxdepth 2 -type d -not -path './.git*' | sort
```

Lists directories up to depth two excluding Git metadata; sorts output.

### 7. `brew install tree`

```bash
brew install tree
tree -L 2
```

Optional tree utility; -L limits depth.

### 8. `code .`

```bash
code .
```

Opens current workspace in VS Code.

## 8. Enterprise configuration

SLNX lists projects; Build.props controls build settings; Packages.props controls NuGet versions.

### 1. `dotnet new globaljson --sdk-version 10.0.403 --roll-forward latestPatch`

```bash
dotnet new globaljson --sdk-version 10.0.403 --roll-forward latestPatch
```

Create only if missing. Pins SDK feature band with latest compatible patch. Earlier 10.0.100 example caused mismatch; use actual installed SDK.

### 2. `cat global.json`

```bash
cat global.json
```

Verify version and rollForward.

### 3. `dotnet new sln -n Project24 --format slnx`

```bash
dotnet new sln -n Project24 --format slnx
```

Creates XML solution; -n names it; –format selects SLNX.

### 4. `cat Project24.slnx`

```bash
cat Project24.slnx
dotnet sln Project24.slnx list
```

Expected empty Solution and no projects until scaffolding.

### 5. `touch Directory.Build.props`

```bash
touch Directory.Build.props
code Directory.Build.props
```

Creates/opens shared MSBuild settings. touch does not truncate existing file.

### 6. `touch Directory.Packages.props`

```bash
touch Directory.Packages.props
code Directory.Packages.props
```

Creates/opens central package management configuration.

### 7. `dotnet nuget locals global-packages --list`

```bash
dotnet nuget locals global-packages --list
```

Displays NuGet package cache path; normally ~/.nuget/packages.

### 8. `dotnet new editorconfig`

```bash
dotnet new editorconfig
code .editorconfig
```

Generate only if absent; edit coding conventions.

### 9. `dotnet new gitignore`

```bash
dotnet new gitignore
code .gitignore
```

Generate only if absent; append project-specific exclusions.

### 10. `touch .gitattributes`

```bash
touch .gitattributes
code .gitattributes
```

Configure text/binary and line-ending rules.

### 11. `touch README.md`

```bash
touch README.md
code README.md
```

Create/open project documentation. Cmd+Shift+V previews Markdown.

### 12. `ls -la`

```bash
ls -la
head -n 20 README.md
wc -l README.md
```

List hidden files and details; show first 20 lines; count newline characters.

### 13. `xmllint --noout Project24.slnx Directory.Build.props Directory.Packages.props`

```bash
xmllint --noout Project24.slnx Directory.Build.props Directory.Packages.props
echo $?
```

Checks XML well-formedness only; immediately inspect exit code (0 success). Optional if xmllint unavailable.

### 14. `dotnet build Project24.slnx`

```bash
dotnet build Project24.slnx
```

An empty solution does not validate actual compilation; repeat after creating projects.

## 9. Solution troubleshooting

MSB3202 indicates a referenced project file cannot be found. Do not add future project paths manually.

### 1. `find . -name "*.slnx" -o -name "*.sln"`

```bash
find . -name "*.slnx" -o -name "*.sln"
find . -name "*.csproj"
```

Locate solution and project files; -o means OR.

### 2. `cp Project24.slnx Project24.slnx.bak`

```bash
cp Project24.slnx Project24.slnx.bak
```

Conditional backup before correcting an erroneous empty solution.

### 3. `printf '<Solution />\n' > Project24.slnx`

```bash
printf '<Solution />\n' > Project24.slnx
```

DESTRUCTIVE to existing solution contents. Only for confirmed empty initial solution with no real project references; never run after scaffolding. \> overwrites file.

### 4. `grep -Rn --include="*.slnx" --include="*.sln" --include="*.props" --include="*.targets" --include="*.csproj" "Project24.Product" .`

```bash
grep -Rn --include="*.slnx" --include="*.sln" --include="*.props" --include="*.targets" --include="*.csproj" "Project24.Product" .
```

Recursively locate stale references; -n prints line numbers; –include limits file types.

## 10. Git ignore and attributes verification

Ignore rules affect untracked files; attributes govern content transformations.

### 1. `tail -n 45 .gitignore`

```bash
tail -n 45 .gitignore
```

Shows last 45 lines.

### 2. `git check-ignore -v .env products.db model.gguf`

```bash
git check-ignore -v .env products.db model.gguf
```

Shows matching ignore rule and source; paths need not exist.

### 3. `git check-attr -a -- Product.cs`

```bash
git check-attr -a -- Product.cs
git check-attr -a -- start.bat
git check-attr -a -- product.png
```

Displays attributes; – separates options from paths. Expected C# LF, batch CRLF, PNG binary.

### 4. `git ls-files --eol`

```bash
git ls-files --eol
```

Shows index and working tree line endings for tracked/staged files.

## 11. First local Git commit

Working directory → index → commit. git add stores blobs and updates index; commit creates tree and commit objects and advances branch.

### 1. `git rev-parse --is-inside-work-tree`

```bash
git rev-parse --is-inside-work-tree
git rev-parse --show-toplevel
```

Expected true and Project24 root.

### 2. `git branch --show-current`

```bash
git branch --show-current
```

Expected main before feature branch.

### 3. `git status`

```bash
git status
git status --short
```

Inspect changes; ?? untracked, A added, M modified, D deleted.

### 4. `git add .`

```bash
git add .
```

Stages eligible changes under current directory; review before committing.

### 5. `git diff --cached --stat`

```bash
git diff --cached --stat
git diff --cached --name-only
git diff --cached
```

Review staged summary, filenames and content against HEAD (empty tree for initial commit). Press q to exit pager. Check secrets.

### 6. `git diff`

```bash
git diff
```

Compares unstaged tracked changes against index.

### 7. `git rm --cached filename`

```bash
git rm --cached filename
```

Conditional example: unstage unwanted newly added file while retaining working copy; replace filename. For already committed secrets, rotate credentials and address history separately.

### 8. `git commit -m "chore: initialize Project24 enterprise workspace"`

```bash
git commit -m "chore: initialize Project24 enterprise workspace"
```

Creates root commit from index; -m supplies message.

### 9. `git log --oneline`

```bash
git log --oneline
git log -1
```

Shows abbreviated history and latest detailed commit.

### 10. `git cat-file -p HEAD`

```bash
git cat-file -p HEAD
git ls-tree HEAD
```

Inspect commit object and root tree; blobs store content, trees store names and references.

### 11. `ls -la .git`

```bash
ls -la .git
cat .git/HEAD
git rev-parse HEAD
```

Inspect metadata, symbolic branch reference and full commit hash. Do not edit .git manually.

### 12. `git status`

```bash
git status
```

Expected clean working tree after commit.

## 12. GitHub remote and authentication

Create empty private Project24 repository at https://github.com/new; no generated README, license or gitignore. Private visibility is a recommendation.

### 1. `git remote -v`

```bash
git remote -v
```

Shows fetch and push URLs; no output if no remote.

### 2. `git remote add origin https://github.com/YOUR_USERNAME/Project24.git`

```bash
git remote add origin https://github.com/YOUR_USERNAME/Project24.git
```

Replace username with actual owner. origin is an alias stored in .git/config. Only add if absent.

### 3. `gh --version`

```bash
gh --version
```

Checks GitHub CLI.

### 4. `brew install gh`

```bash
brew install gh
```

Conditional installation.

### 5. `gh auth login`

```bash
gh auth login
```

Choose GitHub.com, HTTPS, authenticate Git, browser login.

### 6. `gh auth status`

```bash
gh auth status
```

Verify account authentication.

### 7. `gh auth setup-git`

```bash
gh auth setup-git
```

Configure GitHub CLI credential helper.

### 8. `git push -u origin main`

```bash
git push -u origin main
```

Uploads commits and sets upstream tracking. -u means –set-upstream.

### 9. `git branch -vv`

```bash
git branch -vv
git status
```

Verify upstream and clean state.

### 10. `git push`

```bash
git push
```

Future pushes use configured upstream.

### 11. `git pull`

```bash
git pull
```

Fetches and integrates upstream changes; prefer explicit –ff-only when avoiding unexpected merges.

## 13. Phase 2.2 — Feature branch

Execute only after confirming clean main branch. Branches are lightweight references, not duplicated folders.

### 1. `cd ~/project/Project24`

```bash
cd ~/project/Project24
git branch --show-current
git status
```

Verify workspace, main branch and clean state.

### 2. `git pull --ff-only origin main`

```bash
git pull --ff-only origin main
```

Fetch and fast-forward only; stops if history diverges.

### 3. `git switch -c feature/product-microservice`

```bash
git switch -c feature/product-microservice
```

Creates and switches to feature branch; -c means create.

### 4. `git checkout -b feature/product-microservice`

```bash
git checkout -b feature/product-microservice
```

Alternative to switch -c; do not execute both.

### 5. `git branch`

```bash
git branch
cat .git/HEAD
git log --oneline --decorate -5
```

Verify active branch, HEAD and last five commits with reference labels.

### 6. `git push -u origin feature/product-microservice`

```bash
git push -u origin feature/product-microservice
```

Creates remote feature branch and upstream; does not merge main.

### 7. `git branch -vv`

```bash
git branch -vv
git status
```

Verify tracking and working tree.

## 14. Optional and future commands

Not required for the completed workspace. Install infrastructure only in its relevant phase.

### 1. `docker --version`

```bash
docker --version
ollama --version
sqlite3 --version
python3 --version
uv --version
```

Optional tool availability checks.

### 2. `npm ci`

```bash
npm ci
```

Future: installs dependencies from existing lockfile; not applicable before React project creation.

### 3. `dotnet add package Azure.Messaging.ServiceBus`

```bash
dotnet add package Azure.Messaging.ServiceBus
```

Future example only: with central package management, select and register compatible package version in Directory.Packages.props; run against appropriate project.

### 4. `ollama pull qwen3:1.7b`

```bash
ollama pull qwen3:1.7b
```

Future: download candidate local model; verify availability and suitability first.

### 5. `OLLAMA_NUM_PARALLEL=1 OLLAMA_MAX_LOADED_MODELS=1 OLLAMA_KEEP_ALIVE=0 OLLAMA_CONTEXT_LENGTH=2048 OLLAMA_HOST=127.0.0.1:11434 nice -n 10 ollama serve`

```bash
OLLAMA_NUM_PARALLEL=1 OLLAMA_MAX_LOADED_MODELS=1 OLLAMA_KEEP_ALIVE=0 OLLAMA_CONTEXT_LENGTH=2048 OLLAMA_HOST=127.0.0.1:11434 nice -n 10 ollama serve
```

Future example: limit parallelism, loaded models and context; bind localhost; lower process priority. Keep-alive zero unloads after requests unless overridden; agent-level lifecycle will be designed later. Do not start if server already running.

## 15. Configuration and architecture quick reference

| File                     | Purpose                                                                                         |
| ------------------------ | ----------------------------------------------------------------------------------------------- |
| global.json              | SDK selection: 10.0.403, latestPatch                                                            |
| Project24.slnx           | Project membership; currently empty                                                             |
| Directory.Build.props    | net10.0, nullable, implicit usings, warnings as errors, latest analysis, deterministic builds   |
| Directory.Packages.props | ManagePackageVersionsCentrally=true; no packages selected yet                                   |
| .editorconfig            | UTF-8, LF, C# four spaces, React two spaces                                                     |
| .gitignore               | Exclude build outputs, node_modules, secrets, local DBs, logs, model files and temporary backup |
| .gitattributes           | Normalize text, explicit LF/CRLF rules, binary handling                                         |
| README.md                | Planned architecture and roadmap                                                                |

## 16. Troubleshooting and safety

- SDK command not found or application ‘new’ does not exist: inspect SDK list, global.json and executable path; do not uninstall blindly.
- MSB3202: verify actual project paths and SLNX membership.
- Author identity unknown: configure name/email.
- Remote origin already exists: inspect remote URL before changing it.
- Authentication failed: verify gh auth status and credential helper.
- src refspec main does not match any: verify branch and first commit.
- Non-fast-forward: inspect divergent history; do not force push blindly.
- Git does not track empty directories. They appear remotely when files are committed.
- Never commit secrets; review staged content before every commit.
- Git status symbols have two columns: index and working tree.
- GitHub is remote hosting; local commits work offline.

## 17. Maintenance

Append commands after each development step, including phase, purpose, syntax, expected result, errors and whether optional. Keep examples separate from executed commands. Next: Phase 2.3 Product workspace and Domain class library; no application projects have been confirmed created yet.

## Phase 2.3 — Product Microservice and Domain Class Library

### Verify workspace

```bash
cd ~/project/Project24
pwd
git branch --show-current
git status
dotnet --version
```

Purpose: Verify the project location, active feature branch, working directory status and configured .NET SDK.

### Create Product workspace

```bash
mkdir -p src/Services/Product
```

- `mkdir`: Creates directories.
- `-p`: Creates missing parent directories and allows existing directories.

### Explore .NET templates

```bash
dotnet new list
dotnet new classlib --help
```

- `list`: Displays available .NET project templates.
- `--help`: Displays supported template options.

### Create Domain project

```bash
dotnet new classlib \
  -n Project24.Product.Domain \
  -o src/Services/Product/Project24.Product.Domain \
  -f net10.0 \
  --no-restore
```

- `classlib`: Creates a reusable .NET class library.
- `-n`: Specifies the project name.
- `-o`: Specifies the output directory.
- `-f`: Specifies the target framework.
- `--no-restore`: Skips automatic NuGet restore.
- Backslash: Continues a shell command on the next line.

The Domain project contains business entities and rules without dependencies on other application layers.

### Inspect generated files

```bash
ls -la src/Services/Product/Project24.Product.Domain
find src/Services/Product -maxdepth 2 -type f
cat src/Services/Product/Project24.Product.Domain/Project24.Product.Domain.csproj
```

- `ls -la`: Displays detailed directory contents, including hidden files.
- `find`: Searches directory contents.
- `-maxdepth 2`: Limits search depth.
- `-type f`: Selects regular files.
- `cat`: Displays file contents.

### Simplify project configuration

```bash
code src/Services/Product/Project24.Product.Domain/Project24.Product.Domain.csproj
```

Project configuration:

```xml
<Project Sdk="Microsoft.NET.Sdk">
</Project>
```

Shared build properties are inherited from the root Directory.Build.props file.

### Verify inherited MSBuild properties

```bash
dotnet msbuild \
  src/Services/Product/Project24.Product.Domain/Project24.Product.Domain.csproj \
  -getProperty:TargetFramework,Nullable,ImplicitUsings,TreatWarningsAsErrors
```

`-getProperty` displays evaluated MSBuild properties without requiring compilation.

Expected values:

- TargetFramework: net10.0
- Nullable: enable
- ImplicitUsings: enable
- TreatWarningsAsErrors: true

### Remove generated placeholder

```bash
cat src/Services/Product/Project24.Product.Domain/Class1.cs
rm -i src/Services/Product/Project24.Product.Domain/Class1.cs
```

- `rm`: Removes a file.
- `-i`: Requests confirmation before deletion.

Only remove the generated placeholder file.

### Create Domain folders

```bash
mkdir -p src/Services/Product/Project24.Product.Domain/{Entities,ValueObjects,Events,Exceptions,Enums}
```

Brace expansion generates multiple directory arguments in Zsh.

### Final verification

```bash
find src/Services/Product/Project24.Product.Domain -maxdepth 2
git status --short
```

Optional, if tree is installed:

```bash
tree src/Services/Product/Project24.Product.Domain
```

### Documentation maintenance

```bash
code docs/commandused.md
```

Append newly introduced commands to this reference.

### Architecture decisions

- Domain has no project references.
- Domain does not depend on databases or external frameworks.
- Central MSBuild configuration is inherited.
- No additional NuGet packages are required.
- Solution registration and compilation will occur after creating the remaining architecture projects.
- Empty directories are not tracked by Git.

## Phase 2.4 — Application Layer and CQRS

### Create Application class library

```bash
dotnet new classlib \
  -n Project24.Product.Application \
  -o src/Services/Product/Project24.Product.Application \
  -f net10.0 \
  --no-restore
```

- `classlib`: Creates a reusable .NET library.
- `-n`: Project name.
- `-o`: Output directory.
- `-f`: Target framework.
- `--no-restore`: Defers NuGet restore.
- Backslash: Shell line continuation.

### Configure and verify central build properties

```bash
code src/Services/Product/Project24.Product.Application/Project24.Product.Application.csproj

dotnet msbuild \
  src/Services/Product/Project24.Product.Application/Project24.Product.Application.csproj \
  -getProperty:TargetFramework,Nullable,ImplicitUsings,TreatWarningsAsErrors
```

The Application project inherits shared properties from Directory.Build.props. The `-getProperty` option displays evaluated MSBuild properties.

### Remove generated placeholder

```bash
cat src/Services/Product/Project24.Product.Application/Class1.cs

rm -i src/Services/Product/Project24.Product.Application/Class1.cs
```

Only remove the unmodified template placeholder. The `-i` option requests confirmation.

### Create Application and CQRS folders

```bash
mkdir -p src/Services/Product/Project24.Product.Application/{Abstractions,Interfaces,Features,Common,DTOs}

mkdir -p src/Services/Product/Project24.Product.Application/Abstractions/Messaging

mkdir -p src/Services/Product/Project24.Product.Application/Features/Products/Commands/{CreateProduct,UpdateProduct,DeleteProduct}

mkdir -p src/Services/Product/Project24.Product.Application/Features/Products/Queries/{GetProduct,GetProducts,SearchProducts}

mkdir -p src/Services/Product/Project24.Product.Application/Common/{Behaviors,Exceptions,Models,Validation}
```

Brace expansion creates multiple directory arguments. The `-p` option creates missing parent directories.

### Add Application-to-Domain dependency

```bash
dotnet add \
  src/Services/Product/Project24.Product.Application/Project24.Product.Application.csproj \
  reference \
  src/Services/Product/Project24.Product.Domain/Project24.Product.Domain.csproj
```

Adds a ProjectReference to Application.csproj. Application can use Domain entities and business rules without introducing a dependency on Infrastructure.

### Verify project references

```bash
dotnet list \
  src/Services/Product/Project24.Product.Application/Project24.Product.Application.csproj \
  reference
```

Displays existing project-to-project references.

### Verify project structure

```bash
find src/Services/Product/Project24.Product.Application -maxdepth 5

git status --short
```

Optional, if tree is installed:

```bash
tree src/Services/Product/Project24.Product.Application
```

### Architecture decisions

- Application depends on Domain.
- Application does not reference Infrastructure or API.
- CQRS uses separate commands, queries and handlers.
- Initially use lightweight custom CQRS abstractions.
- No additional NuGet packages are required at this stage.
- Empty directories are not tracked by Git.
- Solution restore and compilation are deferred until the remaining projects are created.

## Phase 2.5 — Infrastructure Layer

### Verify existing workspace

```bash
cd ~/project/Project24
pwd
git branch --show-current
dotnet --version
find src/Services/Product -name "*.csproj"
git status --short
```

- `cd`: Changes the working directory.
- `pwd`: Displays the current working directory.
- `git branch --show-current`: Displays the active branch.
- `dotnet --version`: Displays the selected SDK version.
- `find`: Searches the directory hierarchy.
- `-name`: Filters results by filename.
- `"*.csproj"`: Matches .NET project filenames.
- `git status --short`: Displays a compact working tree status.

### Create Infrastructure class library

```bash
dotnet new classlib \
  -n Project24.Product.Infrastructure \
  -o src/Services/Product/Project24.Product.Infrastructure \
  -f net10.0 \
  --no-restore
```

- `classlib`: Creates a reusable .NET class library.
- `-n`: Specifies the project name.
- `-o`: Specifies the output directory.
- `-f`: Specifies the target framework.
- `--no-restore`: Defers NuGet restore.
- Backslash: Continues a shell command on the next line.

### Configure central build properties

```bash
code src/Services/Product/Project24.Product.Infrastructure/Project24.Product.Infrastructure.csproj
```

Initial simplified project configuration:

```xml
<Project Sdk="Microsoft.NET.Sdk">
</Project>
```

The project inherits shared configuration from Directory.Build.props.

### Verify inherited properties

```bash
dotnet msbuild \
  src/Services/Product/Project24.Product.Infrastructure/Project24.Product.Infrastructure.csproj \
  -getProperty:TargetFramework,Nullable,ImplicitUsings,TreatWarningsAsErrors
```

The `-getProperty` option displays evaluated MSBuild properties without compiling the project.

### Remove generated placeholder

```bash
cat src/Services/Product/Project24.Product.Infrastructure/Class1.cs

rm -i src/Services/Product/Project24.Product.Infrastructure/Class1.cs
```

- `cat`: Displays file contents.
- `rm`: Removes a file.
- `-i`: Requests confirmation before deletion.

Only remove the unmodified template placeholder.

### Create Infrastructure folders

```bash
mkdir -p src/Services/Product/Project24.Product.Infrastructure/{Persistence,Repositories,Caching,Messaging,ExternalServices}

mkdir -p src/Services/Product/Project24.Product.Infrastructure/Persistence/{Configurations,Migrations,Interceptors,Seed}

mkdir -p src/Services/Product/Project24.Product.Infrastructure/Messaging/{Publishers,Consumers,Outbox,Inbox}

mkdir -p src/Services/Product/Project24.Product.Infrastructure/ExternalServices/HttpClients
```

- `mkdir`: Creates directories.
- `-p`: Creates missing parent directories and permits existing directories.
- Braces: Zsh brace expansion generates multiple directory arguments.

### Add Infrastructure-to-Application reference

```bash
dotnet add \
  src/Services/Product/Project24.Product.Infrastructure/Project24.Product.Infrastructure.csproj \
  reference \
  src/Services/Product/Project24.Product.Application/Project24.Product.Application.csproj
```

Infrastructure references Application to implement repository and external service interfaces.

### Add Infrastructure-to-Domain reference

```bash
dotnet add \
  src/Services/Product/Project24.Product.Infrastructure/Project24.Product.Infrastructure.csproj \
  reference \
  src/Services/Product/Project24.Product.Domain/Project24.Product.Domain.csproj
```

Infrastructure explicitly references Domain because it directly uses Domain entities.

### Inspect final project configuration

```bash
cat src/Services/Product/Project24.Product.Infrastructure/Project24.Product.Infrastructure.csproj
```

Expected project configuration:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="../Project24.Product.Application/Project24.Product.Application.csproj" />
    <ProjectReference Include="../Project24.Product.Domain/Project24.Product.Domain.csproj" />
  </ItemGroup>
</Project>
```

### Verify project references

```bash
dotnet list \
  src/Services/Product/Project24.Product.Infrastructure/Project24.Product.Infrastructure.csproj \
  reference
```

Displays the Infrastructure project's direct project references.

### Verify folder structure

```bash
find src/Services/Product/Project24.Product.Infrastructure -maxdepth 3

find src/Services/Product -type f -name "*.csproj" | sort

git status --short
```

- `-maxdepth`: Limits search depth.
- `-type f`: Selects regular files.
- Pipe operator: Passes command output into another command.
- `sort`: Sorts the received lines alphabetically.

Optional, if tree is installed:

```bash
tree src/Services/Product/Project24.Product.Infrastructure
```

### Architecture decisions

- Infrastructure references Application and Domain.
- Application does not reference Infrastructure.
- Infrastructure implements Application contracts.
- Domain remains independent of external technology.
- Explicit references are preferred for directly used project types.
- EF Core, SQLite, caching and Azure Service Bus packages will be introduced when required.
- Repository Pattern, Unit of Work, Outbox and Inbox will be implemented incrementally.
- Empty directories are not tracked by Git.
- Solution registration, restore and compilation are deferred until the API project is created.

# Phase 2 — Product Microservice Foundation (Continued)

## 2.6 — Product API Execution and Testing

### Start the Product microservice from the solution root

```bash
dotnet run --project src/Services/Product/Project24.Product.Api/Project24.Product.Api.csproj --launch-profile http
```

**Command explanation:**

- `dotnet run`: Builds and executes a .NET application.
- `--project`: Specifies the executable project.
- `--launch-profile http`: Loads the HTTP profile from Properties/launchSettings.json.

Expected listening address: `http://localhost:5001`.

Keep the API running in Terminal 1 and execute HTTP requests in Terminal 2.

### Test the health endpoint

```bash
curl -i http://localhost:5001/health
```

- `curl`: Command-line HTTP client.
- `-i`: Includes HTTP response headers.
- `/health`: Basic application health endpoint.

Verified result: HTTP 200 OK — Healthy.

### Test the Product endpoint

```bash
curl -i http://localhost:5001/api/products
```

Verified result: HTTP 200 OK.

```json
{
    "service": "Project24.Product.Api",
    "message": "Product microservice is running"
}
```

### Check whether port 5001 is occupied

```bash
lsof -nP -iTCP:5001 -sTCP:LISTEN
```

- `lsof`: Lists open files and network sockets.
- `-n`: Disables hostname resolution.
- `-P`: Displays numeric port numbers.
- `-iTCP:5001`: Filters TCP port 5001.
- `-sTCP:LISTEN`: Displays listening processes.

### Inspect a running process

```bash
ps -p PID -o pid,ppid,command
```

Replace PID with the actual process ID.

### Stop an existing API instance

Preferred method: Press Control+C in the terminal running the API.

Alternative:

```bash
kill -TERM PID
```

Only terminate a process after verifying its identity.

### REST Client extension troubleshooting

```bash
code --list-extensions | grep humao.rest-client

code --uninstall-extension humao.rest-client

code --install-extension humao.rest-client --force
```

- `--list-extensions`: Lists installed VS Code extensions.
- `grep`: Filters matching output.
- `--uninstall-extension`: Removes an extension.
- `--install-extension`: Installs an extension.
- `--force`: Forces the installation operation.

REST Client version 0.25.1 was successfully reinstalled.

The Send Request CodeLens issue remains unverified. cURL is the working alternative.

---

## 2.6.19 — Verify Product Microservice Structure

```bash
find src/Services/Product -type f -name "*.csproj" | sort
```

- `find`: Recursively searches directories.
- `-type f`: Matches files only.
- `-name`: Filters by filename pattern.
- `*.csproj`: Matches C# project files.
- `|`: Pipes output to another command.
- `sort`: Sorts the output alphabetically.

Expected projects:

1. Project24.Product.Domain
2. Project24.Product.Application
3. Project24.Product.Infrastructure
4. Project24.Product.Api

---

## Architecture Documentation

### Create the architecture documentation directory

```bash
mkdir -p docs/Architecture
```

- `mkdir`: Creates directories.
- `-p`: Creates missing parent directories and avoids errors when the directory already exists.

### Copy Markdown documentation from Downloads

```bash
cp -i ~/Downloads/CleanArchitecture.md ~/project/Project24/docs/Architecture/
```

### Copy Word documentation from Downloads

```bash
cp -i ~/Downloads/Project24_CleanArchitecture.docx ~/project/Project24/docs/Architecture/
```

- `cp`: Copies a file.
- `-i`: Requests confirmation before overwriting.
- `~`: Represents the current user's home directory.
- `~/Downloads/`: macOS Downloads directory.

### Verify documentation

```bash
ls -lh docs/Architecture/
```

- `-l`: Displays detailed file information.
- `-h`: Displays human-readable file sizes.

## Phase 3.1 — Product Domain Unit Testing

### Create test project

```bash
mkdir -p tests/UnitTests/Product

dotnet new xunit \
-n Project24.Product.Domain.UnitTests \
-o tests/UnitTests/Product/Project24.Product.Domain.UnitTests \
-f net10.0 \
--no-restore
```

### Configure Central Package Management

Move generated NuGet package versions from the test project file into the root `Directory.Packages.props`.

Preserve existing package metadata.

### Add Domain project reference

```bash
dotnet add \
tests/UnitTests/Product/Project24.Product.Domain.UnitTests/Project24.Product.Domain.UnitTests.csproj \
reference \
src/Services/Product/Project24.Product.Domain/Project24.Product.Domain.csproj
```

### Register test project

```bash
dotnet sln Project24.slnx add \
tests/UnitTests/Product/Project24.Product.Domain.UnitTests/Project24.Product.Domain.UnitTests.csproj
```

### Create test implementation

```bash
touch tests/UnitTests/Product/Project24.Product.Domain.UnitTests/ProductTests.cs

code tests/UnitTests/Product/Project24.Product.Domain.UnitTests/ProductTests.cs
```

### Restore and build

```bash
dotnet restore Project24.slnx

dotnet build Project24.slnx --no-restore
```

### Execute automated tests

```bash
dotnet test Project24.slnx --no-build
```

### Execute filtered tests

```bash
dotnet test Project24.slnx \
--no-build \
--filter "FullyQualifiedName~Constructor"

dotnet test Project24.slnx \
--no-build \
--filter "FullyQualifiedName~UpdateDetails"

dotnet test Project24.slnx \
--no-build \
--filter "FullyQualifiedName~ChangePrice"
```

### Detailed test output

```bash
dotnet test Project24.slnx \
--no-build \
--logger "console;verbosity=detailed"
```

### Collect code coverage

```bash
dotnet test Project24.slnx \
--no-build \
--collect:"XPlat Code Coverage"

find tests -name "coverage.cobertura.xml"
```

### Concepts covered

- xUnit Fact and Theory attributes
- InlineData
- Arrange, Act, Assert pattern
- Generic assertions and exception testing
- Type aliases
- DRY principle
- Reusable test helper methods
- Optional and named parameters
- Null-forgiving operator
- Boundary Value Analysis
- Entity state consistency and failure atomicity
- Idempotent business operations
- Test isolation
- Code coverage

### Test status

Initial test cases: 9 passed.

Extended test suite: 34 total test cases.

Extended suite execution and coverage verification: Pending local verification.

---

# Phase 3.2 — Money Value Object and Domain Exceptions

## Objective

Enhance the Product Domain using Domain-Driven Design by replacing primitive decimal pricing with an immutable Money Value Object and introducing custom Domain exceptions.

## 3.2.1 — Create Domain directories

```bash
mkdir -p src/Services/Product/Project24.Product.Domain/Exceptions

mkdir -p src/Services/Product/Project24.Product.Domain/ValueObjects
```

## 3.2.2 — Create Domain exception classes

```bash
touch src/Services/Product/Project24.Product.Domain/Exceptions/DomainException.cs

touch src/Services/Product/Project24.Product.Domain/Exceptions/InvalidProductException.cs

touch src/Services/Product/Project24.Product.Domain/Exceptions/InvalidMoneyException.cs

touch src/Services/Product/Project24.Product.Domain/Exceptions/CurrencyMismatchException.cs
```

### Exception responsibilities

| Exception                 | Responsibility                            |
| ------------------------- | ----------------------------------------- |
| DomainException           | Abstract base class for Domain exceptions |
| InvalidProductException   | Product business rule violations          |
| InvalidMoneyException     | Invalid monetary values and currencies    |
| CurrencyMismatchException | Incompatible currency operations          |

## 3.2.3 — Create Money Value Object

```bash
touch src/Services/Product/Project24.Product.Domain/ValueObjects/Money.cs

code src/Services/Product/Project24.Product.Domain/ValueObjects/Money.cs
```

### Money features implemented

- Immutable record class
- Value-based equality
- Amount and currency encapsulation
- INR as default currency
- INR, USD and EUR currency support
- Currency normalization
- Decimal precision validation
- Non-negative monetary amounts
- Zero factory method
- Addition and subtraction
- Multiplication by quantity
- Operator overloading
- Currency mismatch validation
- Culture-independent string formatting

## 3.2.4 — Refactor Product entity

```bash
code src/Services/Product/Project24.Product.Domain/Entities/Product.cs
```

### Changes implemented

- Replaced decimal Price with Money.
- Updated Product constructor to accept Money.
- Updated ChangePrice to accept Money.
- Replaced standard argument exceptions with custom Domain exceptions for business validation.
- Preserved Product identity and lifecycle operations.
- Preserved SKU normalization and validation.
- Preserved failure atomicity in UpdateDetails.
- Implemented value-based price comparison.
- Preserved idempotent price updates.

### Business invariants

- Money amount must be zero or positive.
- Product selling price must be strictly positive.
- Product price cannot be null.
- Money supports up to two significant decimal places.
- Addition and subtraction require matching currencies.
- Arithmetic operations return new Money instances.
- Product price updates currently permit changing the currency.

## 3.2.5 — Create Money unit tests

```bash
touch tests/UnitTests/Product/Project24.Product.Domain.UnitTests/MoneyTests.cs

code tests/UnitTests/Product/Project24.Product.Domain.UnitTests/MoneyTests.cs
```

### Money test distribution

| Category                    | Test cases |
| --------------------------- | ---------: |
| Construction and validation |         19 |
| Zero factory                |          2 |
| Value equality              |          3 |
| Addition                    |          3 |
| Subtraction                 |          4 |
| Multiplication              |          4 |
| Formatting                  |          1 |
| Total                       |         36 |

## 3.2.6 — Update Product unit tests

```bash
code tests/UnitTests/Product/Project24.Product.Domain.UnitTests/ProductTests.cs
```

### Product test distribution

| Category                     | Test cases |
| ---------------------------- | ---------: |
| Creation and identity        |          3 |
| Name validation              |          6 |
| Description validation       |          4 |
| SKU validation               |          6 |
| Price validation and updates |         10 |
| UpdateDetails                |          4 |
| Product lifecycle            |          4 |
| Total                        |         37 |

## 3.2.7 — Build and test verification

### Build Domain project

```bash
dotnet build src/Services/Product/Project24.Product.Domain/Project24.Product.Domain.csproj
```

### Restore packages

```bash
dotnet restore Project24.slnx
```

### Build complete solution

```bash
dotnet build Project24.slnx
```

### Clean and rebuild

```bash
dotnet clean Project24.slnx

dotnet build Project24.slnx
```

### Discover tests

```bash
dotnet test Project24.slnx --list-tests
```

### Discover Money tests

```bash
dotnet test Project24.slnx --list-tests | grep MoneyTests
```

### Execute Money tests

```bash
dotnet test Project24.slnx --filter "FullyQualifiedName~MoneyTests"
```

### Execute Product tests

```bash
dotnet test Project24.slnx --filter "FullyQualifiedName~ProductTests"
```

### Execute all tests

```bash
dotnet test Project24.slnx --no-build
```

## 3.2.8 — Code coverage

```bash
dotnet test Project24.slnx --no-build --collect:"XPlat Code Coverage"
```

### Locate coverage reports

```bash
find tests -name "coverage.cobertura.xml"
```

### Inspect coverage summary

```bash
find tests -name "coverage.cobertura.xml" -exec grep -m 1 "<coverage " {} \;
```

## Troubleshooting

### Issue 1 — MSB4024: Root element is missing

**Cause:** Directory.Packages.props contained missing or invalid XML content.

**Resolution:** Restore a valid Project root element in the configuration file.

Temporary configuration proposed:

```xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>
  </PropertyGroup>
</Project>
```

Permanent Central Package Management configuration remains subject to verification of existing package versions.

### Issue 2 — CS1503 and CS0029 compilation errors

**Cause:** ProductTests.cs continued using decimal prices after the Product entity migrated to Money.

**Resolution:**

- Updated constructor arguments.
- Updated price assertions.
- Updated ChangePrice arguments.
- Updated variable types.
- Updated expected exception types.
- Replaced the complete ProductTests.cs implementation.

### Issue 3 — No test matches MoneyTests filter

**Cause:** MoneyTests was not discovered in the compiled test assembly.

**Resolution:** Supplied the complete MoneyTests.cs implementation and rebuilt the solution before test execution.

## C# and architecture concepts learned

- Domain-Driven Design
- Entities and Value Objects
- Primitive obsession
- Domain invariants
- Abstract classes
- Inheritance and polymorphism
- Constructor chaining
- Record classes
- Value equality and reference equality
- Immutability
- Encapsulation
- Operator overloading
- Optional parameters
- Logical pattern matching
- Decimal precision
- Null-forgiving operator
- Custom exception hierarchy
- Idempotency
- Failure atomicity
- xUnit Fact and Theory
- Boundary value testing
- Line coverage and branch coverage

## Dependencies

No additional NuGet packages were introduced for Phase 3.2.

## Final verification results

| Test class   | Passed | Failed |
| ------------ | -----: | -----: |
| ProductTests |     37 |      0 |
| MoneyTests   |     36 |      0 |
| Total        |     73 |      0 |

- Solution build: Successful
- Unit tests: 73 passed
- Test pass rate: 100%
- Code coverage: Collected
- Actual line and branch coverage percentages: Refer to local coverage report
- Implementation and testing: Completed
- Git commit and push: Pending verification

## Next phase

Phase 3.3 — Custom CQRS implementation without MediatR.

---
