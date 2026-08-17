cd "D:\Bitbucket\npa-phase-2-a\NPA.CSD.Importer\NPA.CSD.Importer\NPA.XRM.Bindings"


& 'D:\SDKs\MSCRM 2013 SDK\SDK\Bin\CrmSvcUtil.exe' /url:http://172.16.6.156:5555/CIMSBUILD/XRMServices/2011/Organization.svc /out:NPA.Xrm.Bindings.cs /n:NPA.Bindings /u:petera /p:N1ckFury! /domain:nvisionit

#  .\CrmSvcUtil.exe /url:http://crmhqpta/CRMNPA-IMPORT/XRMServices/2011/Organization.svc /out:NPA.Xrm.Bindings.cs /n:NPA.Bindings /u:crmserviceaccount /p:Password2014 /domain:ndpp