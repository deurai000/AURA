param(
    [int]$Duration = 60
)

$process = Get-Process -Name AURA -ErrorAction SilentlyContinue |
    Select-Object -First 1

if (-not $process) {
    throw "Start AURA before running this test."
}

$logicalCores = [Environment]::ProcessorCount
$processId = $process.Id

$cpuSamples = @()
$memorySamples = @()
$privateSamples = @()
$handleSamples = @()

Write-Host "Monitoring AURA for $Duration seconds..."

for ($i = 0; $i -lt $Duration; $i++) {

    $before = Get-Process -Id $processId
    $startCpu = $before.CPU
    $timer = [System.Diagnostics.Stopwatch]::StartNew()

    Start-Sleep -Seconds 1

    $after = Get-Process -Id $processId
    $timer.Stop()

    $cpu = (($after.CPU - $startCpu) /
        $timer.Elapsed.TotalSeconds /
        $logicalCores) * 100

    $cpuSamples += $cpu
    $memorySamples += ($after.WorkingSet64 / 1MB)
    $privateSamples += ($after.PrivateMemorySize64 / 1MB)
    $handleSamples += $after.HandleCount
}

$result = [PSCustomObject]@{
    Process = "AURA"
    DurationSeconds = $Duration
    AverageCPUPercent = [Math]::Round(
        ($cpuSamples | Measure-Object -Average).Average, 3)
    PeakCPUPercent = [Math]::Round(
        ($cpuSamples | Measure-Object -Maximum).Maximum, 3)
    AverageRAM_MB = [Math]::Round(
        ($memorySamples | Measure-Object -Average).Average, 2)
    PeakRAM_MB = [Math]::Round(
        ($memorySamples | Measure-Object -Maximum).Maximum, 2)
    AveragePrivateMemory_MB = [Math]::Round(
        ($privateSamples | Measure-Object -Average).Average, 2)
    InitialHandles = $handleSamples[0]
    FinalHandles = $handleSamples[-1]
}

$result | Format-List
