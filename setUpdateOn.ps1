$configPath = "C:\CRM.CSD.Importer\NPA.CSD.Importer.exe.config"

$config = [xml](gc $configPath)

$appSettings = $config.configuration.appSettings.add


"Setting Insert to Off"

foreach ($setting in $appSettings) {
    if ($setting.key -eq "insertEnabled") {
        $setting.value = "false"
    }
}

"Setting Update to On"

foreach ($setting in $appSettings) {
    if ($setting.key -eq "updateEnabled") {
        $setting.value = "true"
    }
}

$config.save($configPath)