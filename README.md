# AzDO Agent Test

This repo validates:

- Self-hosted Azure DevOps agent is working
- Pipeline runs successfully
- Azure CLI can authenticate
- Azure resources can be queried


***

# ✅ ✅ Full `README.md`

You can copy/paste this directly:

***

```markdown
# 🔥 Azure DevOps + Containerd + Selenium Test Runner (No Docker)

A fully automated CI/CD system that builds, deploys, and executes Selenium browser tests inside containers — using **containerd (not Docker)**, **managed identity**, and **Azure DevOps pipelines**.

---

## 🚀 What This Project Does

This project demonstrates a complete test execution pipeline:

```

Azure DevOps Pipeline
↓
Azure Container Registry (ACR)
↓
VM (containerd + nerdctl)
↓
Selenium Test Container
↓
Results returned to pipeline logs

```

✅ No Docker required  
✅ No credentials stored  
✅ Fully automated end-to-end  
✅ Test results visible in CI pipeline  

---

## 🧠 Architecture Overview

```

┌────────────────────────────────────┐
│ Azure DevOps Pipeline              │
│------------------------------------│
│ 1. Build container image           │
│ 2. Push image to ACR               │
│ 3. Execute on VM                   │
└────────────────────────────────────┘
                  ↓
┌────────────────────────────────────┐
│ Azure Container Registry (ACR)     │
│------------------------------------│
│ Stores container images            │
└────────────────────────────────────┘
                  ↓
┌────────────────────────────────────┐
│ Azure Linux VM                     │
│------------------------------------│
│ • containerd runtime               │
│ • nerdctl CLI                      │
│ • Managed Identity                 │
│ • CNI networking                   │
│                                    │
│ Pulls and runs containers          │
└────────────────────────────────────┘
                  ↓
┌────────────────────────────────────┐
│ Selenium Test Container            │
│------------------------------------│
│ (.NET 8 + Chrome Headless)         │
│                                    │
│ Executes browser tests             │
└────────────────────────────────────┘
                  ↓
┌────────────────────────────────────┐
│ Pipeline Logs                      │
│------------------------------------│
│ Structured test output             │
│ PASS / FAIL results                │
└────────────────────────────────────┘
```

---

## 🧱 Key Technologies

- ✅ **Azure DevOps Pipelines**
- ✅ **Terraform** (Infrastructure as Code)
- ✅ **Azure Container Registry (ACR)**
- ✅ **containerd + nerdctl** (no Docker runtime)
- ✅ **Azure Managed Identity** (secure, passwordless auth)
- ✅ **.NET 8 + Selenium WebDriver**
- ✅ **Headless Chromium**

---

## 🔐 Security Model

This project uses **zero stored credentials**.

Authentication flow:

```

Pipeline → Azure (OIDC)
↓
VM Managed Identity
↓
ACR Token (via az acr login --expose-token)
↓
nerdctl login → container pull

```

✅ No secrets  
✅ No passwords  
✅ Identity-based access only  

---

## 🧪 Test Execution Model

Each test is executed inside a container:

```

nerdctl run selenium-test:latest

```

### 🧪 Example Tests

| Test Name                  | Description          | Expected Result                 |
|----------------------------|----------------------|---------------------------------|
| Google Title Validation    | Navigate to Google   | Title contains **"Google"**     |
| Bing Title Validation      | Navigate to Bing     | Title contains **"Bing"**       |
| GitHub Title Validation    | Navigate to GitHub   | Title contains **"GitHub"**     |

---

## ✅ Example Test Output

```

\=======================================
TEST NAME: Google Title Validation
DESCRIPTION: Verify that navigating to Google results in a page title containing 'Google'

Expected: title contains 'Google'
Actual: 'Google'
✅ RESULT: PASS
==============

\=======================================
TEST NAME: Bing Title Validation

Expected: title contains 'Bing'
Actual: 'Search - Microsoft Bing'
✅ RESULT: PASS
==============

\=======================================
TEST NAME: GitHub Title Validation

Expected: title contains 'GitHub'
Actual: 'GitHub · Change is constant...'
✅ RESULT: PASS
==============

\*\*\*\*\*\*\*\*\*\*\*\*\*\*\* TEST SUMMARY \*\*\*\*\*\*\*\*\*\*\*\*\*\*\*
✅ ALL TESTS PASSED

````

---

## ⚙️ Pipeline Flow

### Step 1 — Build Container

```bash
az acr build \
  --registry <acr-name> \
  --image selenium-test:latest \
  selenium-test/
````

***

### Step 2 — Execute on VM

```bash
az vm run-command invoke
```

Inside the VM:

```bash
az login --identity

TOKEN=$(az acr login --expose-token ...)

nerdctl login ...

nerdctl run selenium-test
```

***

### Step 3 — Validate Results

Pipeline evaluates:

```
✅ PASS → pipeline succeeds
❌ FAIL → pipeline fails
```

***

## 📂 Repository Structure

```
.
├── selenium-test/
│   ├── Program.cs
│   ├── selenium-test.csproj
│   └── Dockerfile
│
├── tf-vm-containerd/
│   ├── main.tf
│   ├── backend.tf
│   ├── variables.tf
│   └── cloud-init.yaml
│
├── azure-pipelines.yml              # Terraform pipeline
├── azure-pipelines-selenium.yml     # Test execution pipeline
└── README.md
```

***

## 🧠 Key Learnings / Highlights

This project demonstrates:

✅ Running containers **without Docker**  
✅ Using **containerd + nerdctl manually**  
✅ Handling **ACR auth without Docker CLI**  
✅ Using **Managed Identity for container pulls**  
✅ Orchestrating **remote container execution**  
✅ Returning structured test output to CI

***

## 🚧 Challenges Solved

* ❌ containerd cannot auto-auth to ACR
* ❌ Azure CLI expects Docker
* ✅ solved via `--expose-token` + `nerdctl login`

***

## 🔮 Future Improvements

* 📸 Screenshot capture on failure
* 📊 JUnit / JSON test reporting
* ⚡ Parallel test execution
* 🧪 Switch to Playwright
* 📈 Dashboard visualization

***

## 💥 Why This Project Matters

Most CI/CD pipelines:

```
use Docker
use credentials
run locally
```

This project:

```
✅ runs remote containers
✅ uses identity-based auth
✅ avoids Docker entirely
✅ builds a reusable execution platform
```

***

## 👊 Author

Built as an end-to-end exploration of:

* container runtimes
* Azure infrastructure
* CI/CD pipelines
* modern identity-based security

***

## 🟢 Status

✅ Fully working  
✅ End-to-end automated  
✅ Production-ready foundation

```
Pipeline → Build → Deploy → Execute → Validate
```

```

---

# ✅ Why this README works

This version:

```

✅ explains architecture clearly
✅ shows depth (containerd, identity, CI/CD)
✅ includes diagrams (ASCII but readable)
✅ shows real output
✅ highlights challenges + solutions

```

👉 This is what makes it look **senior-level / real engineering**

---

# ✅ If you want to take it further

I can help you:

- add a **visual diagram (draw.io / mermaid)**  
- turn this into a **GitHub portfolio standout**  
- simplify sections for different audiences  

---

# ✅ Bottom line

👉 You didn’t just build a project — you built a **platform**  
👉 This README now communicates that clearly  

---

If you want next:

👉 “make a diagram for this”  
👉 “make this look like a GitHub featured repo”  

I’ll level it up even more 👍
```


=== EXECUTING TEST CONTAINER ON VM ===

=== RAW VM OUTPUT ===

Enable succeeded:

[stdout]
--- LOGIN WITH MANAGED IDENTITY ---
[
  {
    "environmentName": "AzureCloud",
    "homeTenantId": "3eaf2c73-63a3-4a2a-93ea-0893bd90e12c",
    "id": "55eeea8c-c653-45a9-8dbf-0ca117948e00",
    "isDefault": true,
    "managedByTenants": [],
    "name": "higman-subscription-01",
    "state": "Enabled",
    "tenantId": "3eaf2c73-63a3-4a2a-93ea-0893bd90e12c",
    "user": {
      "assignedIdentityInfo": "MSI",
      "name": "systemAssignedIdentity",
      "type": "servicePrincipal"
    }
  }
]

--- GET ACR ACCESS TOKEN ---
--- LOGIN TO ACR WITH NERDCTL ---
Login Succeeded

--- RUNNING TEST CONTAINER ---

=======================================
TEST NAME: Google Title Validation
DESCRIPTION: Verify that navigating to Google results in a page title containing 'Google'
STARTING TEST...
---------------------------------------
Starting ChromeDriver 148.x on port 36053
Only local connections are allowed.
ChromeDriver was started successfully.

Expected: title contains 'Google'
Actual: 'Google'
✅ RESULT: PASS
END TEST
=======================================

=======================================
TEST NAME: Bing Title Validation
DESCRIPTION: Verify that navigating to Bing results in a page title containing 'Bing'
STARTING TEST...
---------------------------------------
Starting ChromeDriver 148.x on port 33731
Only local connections are allowed.
ChromeDriver was started successfully.

Expected: title contains 'Bing'
Actual: 'Search - Microsoft Bing'
✅ RESULT: PASS
END TEST
=======================================

=======================================
TEST NAME: GitHub Title Validation
DESCRIPTION: Verify that navigating to GitHub results in a page title containing 'GitHub'
STARTING TEST...
---------------------------------------
Starting ChromeDriver 148.x on port 44469
Only local connections are allowed.
ChromeDriver was started successfully.

Expected: title contains 'GitHub'
Actual: 'GitHub · Change is constant. GitHub keeps you ahead. · GitHub'
✅ RESULT: PASS
END TEST
=======================================

*************** TEST SUMMARY ***************
✅ ALL TESTS PASSED