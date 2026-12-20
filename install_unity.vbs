Set ws = CreateObject("WScript.Shell")

' Wait for Unity Hub to be ready
WScript.Sleep 2000

' Activate Unity Hub window
ws.AppActivate "cowork"
WScript.Sleep 1000

' Ctrl+1 to go to Installs tab
ws.SendKeys "^1"
WScript.Sleep 2000

' Click Install Editor button - use Tab to navigate and Enter to click
' First try clicking the Install Editor button by sending Tab multiple times then Enter
' Unity Hub layout: Installs tab -> Install Editor button is usually top right

' Alt+F to open File menu, then look for options
' Actually, let's try clicking directly - the Install Editor button
' In Unity Hub, after Ctrl+1, the Install Editor button is at top-right
' Let's use mouse click via coordinates

' Alternative: use keyboard to navigate
' Tab to focus the Install Editor button
ws.SendKeys "{TAB}"
WScript.Sleep 300
ws.SendKeys "{TAB}"
WScript.Sleep 300
ws.SendKeys "{ENTER}"
WScript.Sleep 2000

' Now an install dialog should appear - select 2022.3 LTS
' The default selected version might need to be changed
' Press Tab to navigate to version dropdown
ws.SendKeys "{TAB}"
WScript.Sleep 500
ws.SendKeys "{ENTER}"
WScript.Sleep 1000

' Now should be on the modules selection page
' Just press Enter to install with default modules
ws.SendKeys "{ENTER}"
WScript.Sleep 2000

WScript.Echo "Installation started - check Unity Hub for progress"
