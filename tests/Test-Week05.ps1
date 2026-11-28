param([string]$BaseUrl = 'http://localhost:5085')
$ErrorActionPreference = 'Stop'
$script:pass = 0
$script:fail = 0
function Test-Case($Name, [scriptblock]$Check) {
    try {
        if (-not (& $Check)) { throw 'Unexpected result' }
        $script:pass++
        Write-Host "[PASS] $Name" -ForegroundColor Green
    } catch {
        $script:fail++
        Write-Host "[FAIL] $Name : $($_.Exception.Message)" -ForegroundColor Red
    }
}
Test-Case 'GET customers: HTTP 200 and two demo customers' {
    $r = Invoke-WebRequest "$BaseUrl/api/customers" -UseBasicParsing
    $rows = $r.Content | ConvertFrom-Json
    $r.StatusCode -eq 200 -and $rows.Count -ge 2 -and
      @($rows | Where-Object { $_.status -eq 'Active' }).Count -ge 2
}
Test-Case 'GET contract 1: Draft and correct customer link' {
    $r = Invoke-WebRequest "$BaseUrl/api/contracts/1" -UseBasicParsing
    $c = $r.Content | ConvertFrom-Json
    $customers = Invoke-RestMethod "$BaseUrl/api/customers"
    $matching = @($customers | Where-Object { $_.id -eq $c.customerId -and $_.name -eq $c.customerName })
    $r.StatusCode -eq 200 -and $c.id -eq 1 -and $c.contractNo -eq 'HD-2026-018' -and
      $c.status -eq 'Draft' -and $matching.Count -eq 1
}
Test-Case 'GET missing contract: HTTP 404' {
    try {
        $null = Invoke-WebRequest "$BaseUrl/api/contracts/2147483647" -UseBasicParsing
        $false
    } catch {
        if ($_.Exception.Response) { [int]$_.Exception.Response.StatusCode -eq 404 }
        else { throw }
    }
}
Write-Host "RESULT: $script:pass PASS / $script:fail FAIL"
if ($script:fail -gt 0) { exit 1 }
