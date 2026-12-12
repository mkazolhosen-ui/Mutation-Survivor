$ws = New-Object System.Net.WebSockets.ClientWebSocket
$cts = [Threading.CancellationToken]::None
$ws.ConnectAsync([Uri]'ws://localhost:9001', $cts).Wait(5000)
Write-Output ('open: ' + ($ws.State -eq 'Open'))
Start-Sleep -Seconds 2
Write-Output ('after2s: ' + $ws.State)
$ws.Dispose()
