using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace OrganicBillingSystem
{
    public static class GoogleDriveHelper
    {
        private static readonly string[] Scopes =
        {
            DriveService.Scope.DriveFile
        };

        private static readonly string ApplicationName = "Organic Billing System";

        private static readonly string CredentialPath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                         "OrganicBillingSystem_Token");

        private static readonly string ClientSecretPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                         "Credentials",
                         "client_secret.json");

        public static string UploadFile(string filePath)
        {
            try
            {
                UserCredential credential;

                using (var stream = new FileStream(ClientSecretPath, FileMode.Open, FileAccess.Read))
                {
                    credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                        GoogleClientSecrets.FromStream(stream).Secrets,
                        Scopes,
                        "user",
                        CancellationToken.None,
                        new FileDataStore(CredentialPath, true)
                    ).Result;
                }

                var service = new DriveService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = ApplicationName
                });

                var fileMetadata = new Google.Apis.Drive.v3.Data.File
                {
                    Name = Path.GetFileName(filePath)
                };

                FilesResource.CreateMediaUpload request;
                using (var fs = new FileStream(filePath, FileMode.Open))
                {
                    request = service.Files.Create(fileMetadata, fs, "application/pdf");
                    request.Fields = "id";
                    request.Upload();
                }

                var uploadedFile = request.ResponseBody;

                var permission = new Google.Apis.Drive.v3.Data.Permission
                {
                    Type = "anyone",
                    Role = "reader"
                };

                service.Permissions.Create(permission, uploadedFile.Id).Execute();

                return $"https://drive.google.com/file/d/{uploadedFile.Id}/view";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Google Drive Upload Failed:\n\n" + ex.Message,
                    "Drive Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return null;
            }
        }
    }
}