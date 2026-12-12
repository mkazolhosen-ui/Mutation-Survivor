$ws = New-Object System.Net.WebSockets.ClientWebSocket
$cts = [Threading.CancellationToken]::None
$ws.ConnectAsync([Uri]'ws://localhost:9001', $cts).Wait(5000)
function Send($obj) {
  $json = $obj | ConvertTo-Json -Depth 6 -Compress
  $bytes = [Text.Encoding]::UTF8.GetBytes($json)
  $ws.SendAsync([ArraySegment[byte]]::new($bytes), 'Text', $true, $cts).Wait(5000)
}
function RecvAll([int]$waitMs) {
  $buf = New-Object byte[] 262144
  $out = ''
  $sw = [Diagnostics.Stopwatch]::StartNew()
  while ($sw.ElapsedMilliseconds -lt $waitMs) {
    if ($ws.State -ne 'Open') { break }
    $task = $ws.ReceiveAsync([ArraySegment[byte]]::new($buf), $cts)
    while (-not $task.IsCompleted) {
      if ($task.IsCanceled) { return $out }
      Start-Sleep -Milliseconds 50
    }
    if ($task.Result.MessageType -eq 'Close') { break }
    $out += [Text.Encoding]::UTF8.GetString($buf, 0, $task.Result.Count)
    if ($out -match '"id"') { break }
  }
  return $out
}
Send @{ jsonrpc='2.0'; id=1; method='initialize'; params=@{ protocolVersion='2025-03-26'; capabilities=@{}; clientInfo=@{ name='pwsh'; version='1.0' } } }
$init = RecvAll 4000
Write-Output "INIT: $init"
if ($init -match '"serverInfo"') {
  Send @{ jsonrpc='2.0'; method='notifications/initialized' }
  Send @{ jsonrpc='2.0'; id=2; method='tools/list'; params=@{} }
  Write-Output ("TOOLS: " + (RecvAll 6000))
}
