using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace TempWidgetV4.Services
{
    /// <summary>
    /// Windows Görev Zamanlayıcı COM API (Schedule.Service) ile UAC sormadan otomatik başlatmayı yönetir.
    /// </summary>
    public static class StartupTaskManager
    {
        private const string StartupTaskName = "TempWidgetV4";

        public static bool IsEnabled()
        {
            object? serviceObj = null;
            object? rootFolderObj = null;
            object? taskObj = null;

            try
            {
                var taskServiceType = Type.GetTypeFromProgID("Schedule.Service");
                if (taskServiceType == null)
                    return false;

                serviceObj = Activator.CreateInstance(taskServiceType);
                if (serviceObj == null)
                    return false;

                dynamic service = serviceObj;
                service.Connect(Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                rootFolderObj = service.GetFolder("\\");
                dynamic rootFolder = rootFolderObj;
                taskObj = rootFolder.GetTask(StartupTaskName);
                return taskObj != null;
            }
            catch
            {
                return false;
            }
            finally
            {
                SafeReleaseComObject(taskObj);
                SafeReleaseComObject(rootFolderObj);
                SafeReleaseComObject(serviceObj);
            }
        }

        public static bool Enable(string taskDescription)
        {
            string? exePath = GetCurrentExecutablePath();
            if (string.IsNullOrWhiteSpace(exePath))
                return false;

            object? serviceObj = null;
            object? rootFolderObj = null;
            object? taskDefObj = null;
            object? triggerObj = null;
            object? actionObj = null;

            try
            {
                var taskServiceType = Type.GetTypeFromProgID("Schedule.Service");
                if (taskServiceType == null)
                    return false;

                serviceObj = Activator.CreateInstance(taskServiceType);
                if (serviceObj == null)
                    return false;

                dynamic service = serviceObj;
                service.Connect(Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                rootFolderObj = service.GetFolder("\\");
                dynamic rootFolder = rootFolderObj;

                taskDefObj = service.NewTask(0);
                dynamic taskDef = taskDefObj;

                string currentUser = GetCurrentWindowsUser();

                taskDef.RegistrationInfo.Description = taskDescription;
                taskDef.Principal.UserId = currentUser;
                taskDef.Principal.LogonType = 3; // TASK_LOGON_INTERACTIVE_TOKEN
                taskDef.Principal.RunLevel = 1;  // TASK_RUNLEVEL_HIGHEST

                taskDef.Settings.Enabled = true;
                taskDef.Settings.DisallowStartIfOnBatteries = false;
                taskDef.Settings.StopIfGoingOnBatteries = false;
                taskDef.Settings.ExecutionTimeLimit = "PT0S";
                taskDef.Settings.MultipleInstances = 2; // TASK_INSTANCES_IGNORE_NEW

                triggerObj = taskDef.Triggers.Create(9); // TASK_TRIGGER_LOGON
                dynamic trigger = triggerObj;
                trigger.UserId = currentUser;
                trigger.Delay = "PT5S";

                actionObj = taskDef.Actions.Create(0); // TASK_ACTION_EXEC
                dynamic action = actionObj;
                action.Path = exePath;
                action.WorkingDirectory = Path.GetDirectoryName(exePath) ?? string.Empty;

                rootFolder.RegisterTaskDefinition(
                    StartupTaskName,
                    taskDef,
                    6, // TASK_CREATE_OR_UPDATE
                    currentUser,
                    null,
                    3, // TASK_LOGON_INTERACTIVE_TOKEN
                    null);

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                SafeReleaseComObject(actionObj);
                SafeReleaseComObject(triggerObj);
                SafeReleaseComObject(taskDefObj);
                SafeReleaseComObject(rootFolderObj);
                SafeReleaseComObject(serviceObj);
            }
        }

        public static bool Disable()
        {
            object? serviceObj = null;
            object? rootFolderObj = null;

            try
            {
                var taskServiceType = Type.GetTypeFromProgID("Schedule.Service");
                if (taskServiceType == null)
                    return false;

                serviceObj = Activator.CreateInstance(taskServiceType);
                if (serviceObj == null)
                    return false;

                dynamic service = serviceObj;
                service.Connect(Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                rootFolderObj = service.GetFolder("\\");
                dynamic rootFolder = rootFolderObj;
                rootFolder.DeleteTask(StartupTaskName, 0);
                return true;
            }
            catch
            {
                return !IsEnabled();
            }
            finally
            {
                SafeReleaseComObject(rootFolderObj);
                SafeReleaseComObject(serviceObj);
            }
        }

        private static string? GetCurrentExecutablePath()
        {
            try
            {
                string? path = Process.GetCurrentProcess().MainModule?.FileName;
                if (!string.IsNullOrWhiteSpace(path))
                    return path;
            }
            catch
            {
                // MainModule erişilemezse EntryAssembly yoluna dön.
            }

            return Assembly.GetEntryAssembly()?.Location;
        }

        private static string GetCurrentWindowsUser()
        {
            try
            {
                using var identity = WindowsIdentity.GetCurrent();
                if (!string.IsNullOrWhiteSpace(identity.Name))
                    return identity.Name;
            }
            catch
            {
                // Okunamazsa ortam değişkenlerine dön.
            }

            return string.IsNullOrWhiteSpace(Environment.UserDomainName)
                ? Environment.UserName
                : $"{Environment.UserDomainName}\\{Environment.UserName}";
        }

        private static void SafeReleaseComObject(object? comObject)
        {
            if (comObject != null && Marshal.IsComObject(comObject))
            {
                try
                {
                    Marshal.FinalReleaseComObject(comObject);
                }
                catch
                {
                    // COM serbest bırakma hatasını yoksay.
                }
            }
        }
    }
}
