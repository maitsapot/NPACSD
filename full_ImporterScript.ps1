"All except Groups and Group Items"

"Setting Date Config"
C:\CRM.CSD.Importer\Set-ImportDateConfigEmpty.ps1

"Performing Insert"
C:\CRM.CSD.Importer\setInsertOn.ps1

C:\CRM.CSD.Importer\NPA.CSD.Importer.exe "all"
C:\CRM.CSD.Importer\NPA.CSD.Importer.exe "suppliernumbers"

C:\CRM.CSD.Importer\NPA.CSD.Importer.exe "suppliercommoditygroup"

"Performing Update"
C:\CRM.CSD.Importer\setUpdateOn.ps1

C:\CRM.CSD.Importer\NPA.CSD.Importer.exe "all"

"Groups and Group Items"
 

"Performing Insert"
C:\CRM.CSD.Importer\setInsertOn.ps1


C:\CRM.CSD.Importer\NPA.CSD.Importer.exe "commoditygroupitem"

"Performing Update"
C:\CRM.CSD.Importer\setUpdateOn.ps1

C:\CRM.CSD.Importer\NPA.CSD.Importer.exe "suppliercommoditygroup"



"Setting Date Config"
C:\CRM.CSD.Importer\Set-ImportDateConfigDefault.ps1

