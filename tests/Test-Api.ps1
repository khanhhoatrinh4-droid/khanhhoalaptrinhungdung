# PowerShell 7. Chỉ bỏ kiểm tra chứng chỉ khi thử tại localhost.
$ErrorActionPreference = 'Stop'
function Check($method, $path, $status, $body = $null) {
    $options = @{Method=$method; Uri="https://localhost:7123/$path"; SkipCertificateCheck=$true; SkipHttpErrorCheck=$true}
    if ($body) { $options.Body = $body | ConvertTo-Json; $options.ContentType = 'application/json; charset=utf-8' }
    $r = Invoke-WebRequest @options
    if ([int]$r.StatusCode -ne $status) { throw "$method $path -> $($r.StatusCode): $($r.Content)" }
    if ($r.Content) { return ($r.Content | ConvertFrom-Json) }
}
$null = Check GET 'swagger/v1/swagger.json' 200
foreach ($resource in 'categories','customers') {
    $path = "api/$resource"
    $token = [guid]::NewGuid().ToString('N')
    $customer = $resource -eq 'customers'
    $key = if ($customer) {'customerId'} else {'categoryId'}
    $name = if ($customer) {'customerName'} else {'categoryName'}
    $body = @{}
    $body[$name] = $token
    if ($customer) { $body.phoneNumber = (Get-Random -Minimum 100000000 -Maximum 999999999).ToString() }
    $existing = @(Check GET $path 200)
    $created = Check POST $path 201 $body
    $url = "$path/$($created.$key)"
    try {
        if ((Check GET $url 200).$name -ne $token) {throw "Sai tên khi đọc"}
        if ((Check GET "$path/search?keyword=$($token.ToUpper())" 200).$key -ne $created.$key) {throw "Sai kết quả tìm tên"}
        if ($customer) {
            if ((Check GET "$path/search?keyword=$($body.phoneNumber)" 200).$key -ne $created.$key) {throw "Sai kết quả tìm SĐT"}
            Check POST $path 409 $body | Out-Null
            $bad = $body.Clone(); $bad.rewardPoints = -1
            Check PUT $url 400 $bad | Out-Null
            $bad = $body.Clone(); $bad.phoneNumber = $existing[0].phoneNumber
            Check PUT $url 409 $bad | Out-Null
        }
        $body[$name] = ' '
        Check PUT $url 400 $body | Out-Null
        $body[$name] = "Sua $token"
        Check PUT $url 204 $body
        if ((Check GET $url 200).$name -ne $body[$name]) {throw "Chưa cập nhật"}
    } finally { Check DELETE $url 204 }
    Check GET $url 404 | Out-Null
    Write-Output "$resource OK"
}
