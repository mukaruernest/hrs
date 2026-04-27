# Game Store Backend
The .NET Backend for the Game Store application


## Log-in to registry
az acr login -n registryname

## To create the Container Apps Environment
```powershell
az containerapp env create -n cae-hrs-dev-eastus2-01 -g rg-hrms-dev-eastUS-01 --location eastus2 --logs-destination none
```

## To create container App
```
az containerapp create -n ca-hrs-api-dev -g rg-hrms-dev-eastUS-01 --environment cae-hrs-dev-eastus2-01 --image crhrsdev01.azurecr.io/hrs-api:1.0.1 --registry-server crhrsdev01.azurecr.io --registry-identity /subscriptions/49d56a08-9dfb-4797-9c4f-78cb7ec63b16/resourcegroups/rg-hrms-dev-eastUS-01/providers/Microsoft.ManagedIdentity/userAssignedIdentities/id-hms-dev-eastus-01
```

## To update the container app
```powershell
$imageTag = "1.0.0"
$registry = "crhrsdev01.azurecr.io"

dotnet publish /t:PublishContainer -p ContainerImageTag=$imageTag -p ContainerRegistry=$registry

az containerapp update -n ca-hrs-api-dev -g rg-hrms-dev-eastUS-01 --image $registry/hrs-api:$imageTag
```