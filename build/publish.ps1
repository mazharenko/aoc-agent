param(
    [Parameter(Mandatory=$true)]
    [string]$version, 

    [Parameter(Mandatory=$true)]
    [string]$nugetApiKey
)

$PSNativeCommandUseErrorActionPreference = $true
$ErrorActionPreference = 'Stop'

dotnet pack "./src/AoCAgent/AoCAgent.csproj" -c Release -o "./nuget" -p:Version=$version -p:PackageVersion=$version

foreach($file in (Get-ChildItem "nuget" -Recurse -Include *.nupkg)) {
	dotnet nuget push $file --api-key $nugetApiKey --source https://api.nuget.org/v3/index.json
}
