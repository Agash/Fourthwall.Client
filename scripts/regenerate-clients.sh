#!/usr/bin/env bash
# Regenerates Fourthwall.Client.Generated from Fourthwall's published contracts: the Platform API, the Membership API
# and the Storefront API. specs/ keeps each contract as corrected by patch-openapi.cs.
# --offline generates from the contracts already in specs/.

set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")/.."

if [[ "${1:-}" != "--offline" ]]; then
    downloads="$(mktemp -d)"
    trap 'rm -rf "$downloads"' EXIT
    for api in platform membership storefront; do
        curl --fail --silent --show-error --location \
            --output "$downloads/$api.json" "https://docs.fourthwall.com/openapi/$api.json"
        dotnet run --file scripts/patch-openapi.cs -- "$downloads/$api.json" "specs/fourthwall-$api.json"
    done
fi

dotnet tool restore
generate() {
    local output="src/Fourthwall.Client.Generated/$4"
    dotnet kiota generate \
        --language CSharp \
        --openapi "specs/fourthwall-$1.json" \
        --class-name "$2" \
        --namespace-name "$3" \
        --output "$output" \
        --exclude-backward-compatible \
        --additional-data false \
        --clean-output
    rm -f "$output/.kiota.log"
}
generate platform FourthwallApiClient Fourthwall.Client.Generated Generated
generate membership FourthwallMembershipClient Fourthwall.Client.Generated.Membership Membership
generate storefront FourthwallStorefrontClient Fourthwall.Client.Generated.Storefront Storefront
