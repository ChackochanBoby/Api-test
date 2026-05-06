# ASP.NET API Call — Work Notes

A reference guide for working on the API call task across Linux (home) and Windows/VS 2010 (office).

---

## The Plan

- Write and test the API call at home on Linux using VS Code + dotnet console project
- Once it works, copy the `CallApi()` function into the office ASPX project in VS 2010
- Use Git/GitHub to sync code between home and office

---

## Linux Setup (Home)

### 1. Install dotnet SDK
```bash
yay -S dotnet-sdk
```

### 2. Create the project
```bash
mkdir ApiTest && cd ApiTest
dotnet new console
code .
```

### 3. Add a .gitignore before committing
```bash
echo "obj/
bin/
*.user" > .gitignore
```

### 4. Init Git and push to GitHub
```bash
git init
git add .
git commit -m "initial api test"
git branch -M main
git remote add origin https://github.com/your-username/ApiTest.git
git push -u origin main
```

---

## Writing the Code

All code goes in `Program.cs`. This is the only file you need to touch.

### Template (works with any GET API)
```csharp
using System;
using System.Net;
using System.IO;

class Program
{
    static void Main()
    {
        // Replace URL and parameters with the real ones from office
        string result = CallApi("https://their-api-url.com/endpoint", "param1=value1&param2=value2");
        Console.WriteLine(result);
    }

    static string CallApi(string baseUrl, string queryString)
    {
        string fullUrl = queryString == "" ? baseUrl : baseUrl + "?" + queryString;

        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(fullUrl);
        request.Method = "GET";
        request.ContentType = "application/json";

        try
        {
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string jsonResult = reader.ReadToEnd();
            reader.Close();
            response.Close();
            return jsonResult;
        }
        catch (WebException ex)
        {
            return "Error: " + ex.Message;
        }
    }
}
```

### Test with a public API first (JSONPlaceholder)
```csharp
string result = CallApi("https://jsonplaceholder.typicode.com/users", "");
```

### Run it
```bash
dotnet run
```

---

## Rules — Keep Code Compatible with VS 2010 / .NET 3.5

These are important. If you use modern C# features the office project will break.

| Use This ✅ | Avoid This ❌ | Reason |
|---|---|---|
| `HttpWebRequest` | `HttpClient` | HttpClient needs .NET 4.5+ |
| `"Hello " + name` | `$"Hello {name}"` | String interpolation needs C# 6+ |
| `WebException` | `catch (Exception e) when (...)` | Exception filters need C# 6+ |
| `new Dictionary<string, string>()` | `new()` | Target-typed new needs C# 9+ |

---

## Syncing with Office (Windows)

### At home — after making changes
```bash
git add .
git commit -m "describe what you changed"
git push
```

### At office — pull latest code
```bash
# open Git Bash on Windows
git pull
```

---

## Using the Code in VS 2010 (Office)

### 1. Create the correct project
- File → New → Project
- Left panel: expand **Visual C#** (NOT Visual Basic)
- Select **Web** → **ASP.NET Web Application**
- Name it and click OK

### 2. Understand the files
```
YourProject/
├── Default.aspx        ← the page (HTML)
├── Default.aspx.cs     ← write your C# here
└── Web.config          ← ignore for now
```

### 3. Add a label to Default.aspx
```html
<asp:Label ID="ResultLabel" runat="server" Text=""></asp:Label>
```

### 4. Paste the CallApi function into Default.aspx.cs
```csharp
public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Call the API when the page loads
        string result = CallApi("https://their-api-url.com/endpoint", "param1=value1");
        ResultLabel.Text = result;
    }

    // Paste this function as-is from your console project
    string CallApi(string baseUrl, string queryString)
    {
        string fullUrl = queryString == "" ? baseUrl : baseUrl + "?" + queryString;

        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(fullUrl);
        request.Method = "GET";
        request.ContentType = "application/json";

        try
        {
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string jsonResult = reader.ReadToEnd();
            reader.Close();
            response.Close();
            return jsonResult;
        }
        catch (WebException ex)
        {
            return "Error: " + ex.Message;
        }
    }
}
```

### 5. Run it in VS 2010
- Press **F5** or click the green play button
- The browser opens and you should see the API response on the page

---

## Checking .NET Version at Office

Open Command Prompt and run:
```cmd
reg query "HKLM\SOFTWARE\Microsoft\NET Framework Setup\NDP" /s /v Version
```

---

## Quick Reference

| Task | Command |
|---|---|
| Run the project | `dotnet run` |
| Save and push changes | `git add . && git commit -m "message" && git push` |
| Pull latest at office | `git pull` |
| Check dotnet version | `dotnet --version` |
