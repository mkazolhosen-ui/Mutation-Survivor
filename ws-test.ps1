$ws = New-Object System.Net.WebSockets.ClientWebSocket
$ws.ConnectAsync([Uri]'ws://localhost:9001/mcp', [Threading.CancellationToken]::None).Wait(5000)
$init = '{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2024-11-05","capabilities":{},"clientInfo":{"name":"pwsh","version":"1.0"}}}'
$bytes = [Text.Encoding]::UTF8.GetBytes($init)
$ws.SendAsync([ArraySegment[byte]]::new($bytes), 'Text', $true, [Threading.CancellationToken]::None).Wait(5000)
$buf = New-Object byte[] 65536
$ct = [Threading.CancellationToken]::None
$task = $ws.ReceiveAsync([ArraySegment[byte]]::new($buf), $ct)
while (-not $task.IsCompleted) { Start-Sleep -Milliseconds 100 }
$out = [Text.Encoding]::UTF8.GetString($buf, 0, $task.Result.Count)
Write-Output "RECV: $out"
