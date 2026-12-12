$ws = New-Object System.Net.WebSockets.ClientWebSocket
$cts = [Threading.CancellationToken]::None
$ws.ConnectAsync([Uri]'ws://localhost:9001', $cts).Wait(5000)
Write-Output "state: $($ws.State)"
$buf = New-Object byte[] 262144
$sw = [Diagnostics.Stopwatch]::StartNew()
$task = $ws.ReceiveAsync([ArraySegment[byte]]::new($buf), $cts)
while (-not $task.IsCompleted) {
  if ($ws.State -ne 'Open') { Write-Output "closed"; break }
  Start-Sleep -Milliseconds 100
  if ($sw.ElapsedMilliseconds -gt 8000) { Write-Output "timeout waiting"; break }
}
if ($task.IsCompleted -and $task.Result.Count -gt 0) {
  Write-Output ("GOT: " + [Text.Encoding]::UTF8.GetString($buf, 0, $task.Result.Count))
}
