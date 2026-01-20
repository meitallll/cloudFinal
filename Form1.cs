using cloudFinal.DataStructures;
using Microsoft.Azure.Cosmos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cloudFinal
{
    public partial class Form1 : Form
    {
        private string developerId = ConfigurationManager.AppSettings["DeveloperId"];
        private string developerName = ConfigurationManager.AppSettings["DeveloperFullName"];
        private string developerMail = ConfigurationManager.AppSettings["DeveloperMail"];

        private string uri = ConfigurationManager.AppSettings["URI"];
        private string primaryKey = ConfigurationManager.AppSettings["PrimaryKey"];
        private string envType = ConfigurationManager.AppSettings["EnvType"];


        private string logFolderName = ConfigurationManager.AppSettings["Log Folder"];
        private string logFileName = ConfigurationManager.AppSettings["Log File Name"];
        private CosmosClient myCosmosClient;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                myCosmosClient = new CosmosClient(uri, primaryKey);
                MessageBox.Show("cosmos client creation succeeded",
                    "cosmos client was created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                
            }
            catch
            {
                MessageBox.Show("cosmos client creation failed",
                  "cosmos client was failed",
                  MessageBoxButtons.OK,
                  MessageBoxIcon.Stop);

            }
            textBoxId.Text = developerId;
            textBoxName.Text = developerName;
            textBox_mail.Text = developerMail;

            textBox_envType.Text = envType;
            textBox_Uri.Text = uri;
            textBox_primaryKey.Text = primaryKey;

            WriteToLog("starting my cloud app");
        }
        private void WriteToLog(string logMessage)
        {
            try
            {
                string logFullPath = Path.Combine(logFolderName, logFileName);
                string fullLogMessage = $"{DateTime.Now:dd-MM-yyyy HH:mm:ss}: {logMessage}\n";
                if (!File.Exists(logFullPath))
                {
                    if (!Directory.Exists(logFolderName))
                        Directory.CreateDirectory(logFolderName);
                    File.Create(logFullPath);
                }
                File.AppendAllText(logFullPath, fullLogMessage);

            }
            catch (Exception myException)
            {
                MessageBox.Show("The operation '" + logMessage + "'was not append to the log,we got:" + myException.Message);

            }
        }
        private void tabPage2_Enter(object sender, EventArgs e)
        {
            getUpdatedLogData();
        }
        private void btn_refreshData_Click(object sender, EventArgs e)
        {
            getUpdatedLogData();
        }
      
        private void getUpdatedLogData()
        {
            try
            {
                string logFullPath = Path.Combine(logFolderName, logFileName);
                if (File.Exists(logFullPath))
                {
                    string logData = File.ReadAllText(logFullPath, Encoding.UTF8);
                    richTextBox_logData.Text = logData;
                }
                else
                {
                    if (!Directory.Exists(logFolderName)) Directory.CreateDirectory(logFolderName);
                    File.Create(logFullPath);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading log File...\n" + ex.Message,
                                "Error loading Log file",
                                    MessageBoxButtons.OK, MessageBoxIcon.Stop);

            }
        }

        private void btn_resetData_Click(object sender, EventArgs e)
        {
            try
            {
                string logFullPath = Path.Combine(logFolderName, logFileName);


                File.WriteAllText(logFullPath, string.Empty, Encoding.UTF8);


                getUpdatedLogData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resetting log file...\n" + ex.Message,
                                "Error resetting log file",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Stop);
            }
        }

        private async void button_CrateDataInCloud_Click(object sender, EventArgs e)
        {
            string dbNameToCreate = textBox_DatabaseNameToCreate.Text;
            string containerNameToCreate = textBox_containerNameToCreate.Text;
            await createDBandContainerInCloud(dbNameToCreate, containerNameToCreate);
        }

        private async Task createDBandContainerInCloud(string dbNameToCreate, string containerNameToCreate)
        {
            MessageBox.Show("DB:" + dbNameToCreate + "\nTable:" + containerNameToCreate);
            DatabaseResponse databaseResponse = await myCosmosClient.CreateDatabaseIfNotExistsAsync(dbNameToCreate);
            System.Net.HttpStatusCode dbCreationStatus = databaseResponse.StatusCode;
            if (dbCreationStatus == System.Net.HttpStatusCode.Created)
            {
                MessageBox.Show("DB'" + dbNameToCreate + "'was created",
                                "ceation succeeded",
                                 MessageBoxButtons.OK);
                WriteToLog("DBName '" + dbNameToCreate + "' was created by me");
            }
            else if (dbCreationStatus == System.Net.HttpStatusCode.OK)
                MessageBox.Show("DB'" + dbNameToCreate + "'wasnt created",
                                "already exist",
                                 MessageBoxButtons.OK);
            else
            {
                MessageBox.Show("DB'" + dbNameToCreate + "'wasnt created",
                                "DB creation failed",
                                 MessageBoxButtons.OK);
                return;
            }
            //step 2 table creation
            if (string.IsNullOrEmpty(containerNameToCreate)) return;
            Database dbobj = databaseResponse.Database;
            ContainerResponse ContainerResponse = await dbobj.CreateContainerIfNotExistsAsync(containerNameToCreate, "/id");
            System.Net.HttpStatusCode tableCreationStatus = ContainerResponse.StatusCode;
            if (tableCreationStatus == System.Net.HttpStatusCode.Created)
            {
                MessageBox.Show("Table'" + containerNameToCreate + "'was created",
                                "ceation succeeded",
                                 MessageBoxButtons.OK);
                WriteToLog($"Container '{containerNameToCreate}' created successfully");
            }
            else if (tableCreationStatus == System.Net.HttpStatusCode.OK)
                MessageBox.Show("Table'" + containerNameToCreate + "'wasnt created",
                                "table already exist",
                                 MessageBoxButtons.OK);
            else
                MessageBox.Show("Table'" + containerNameToCreate + "'wasnt created",
                                "table creation failed",
                                 MessageBoxButtons.OK);


        }

        private async void btn_Ex38_Click_1(object sender, EventArgs e)
        {
            LoadEx38DataAsync();

        }
        private async Task LoadEx38DataAsync()
        {
            List<string> results = await getTotalNumOfObjectsForEachTableAsync();
            comboBox_Ex38.DataSource = results;

            List<SearchResultsDBAndContainers> resultsasListOfClasses = await getTotalNumOfObjectsForEachTableClassViewAsync();
            dataGridView_Ex38.DataSource = resultsasListOfClasses;
            dataGridView_Ex38.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn colum in dataGridView_Ex38.Columns)
            {
                colum.DefaultCellStyle.Font = new Font("Arial", 17);
                colum.DefaultCellStyle.ForeColor = Color.Cyan;
            }

        }


        private async Task<List<SearchResultsDBAndContainers>> getTotalNumOfObjectsForEachTableClassViewAsync()
        {
            List<SearchResultsDBAndContainers> result = new List<SearchResultsDBAndContainers>();
            FeedIterator<DatabaseProperties> dbIterator = myCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDBProp in await dbIterator.ReadNextAsync())
                {
                    Database databaseRefObj = myCosmosClient.GetDatabase(currentDBProp.Id);
                    FeedIterator<ContainerProperties> tableIterator =
                        databaseRefObj.GetContainerQueryIterator<ContainerProperties>();
                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTableProp in await tableIterator.ReadNextAsync())
                        {
                            int totalNumOfObjInCurrentTable = 0;
                            Microsoft.Azure.Cosmos.Container tableRefObj = myCosmosClient.GetContainer(currentDBProp.Id, currentTableProp.Id);
                            FeedIterator<object> objIterator = tableRefObj.GetItemQueryIterator<object>();
                            while (objIterator.HasMoreResults)
                            {
                                foreach (object currentobj in await objIterator.ReadNextAsync())
                                    totalNumOfObjInCurrentTable++;


                            }
                            result.Add(new SearchResultsDBAndContainers
                            {
                                DatabaseName = currentDBProp.Id,
                                ContainerName = currentTableProp.Id,
                                TotalNumOfObj = totalNumOfObjInCurrentTable
                            });
                        }
                    }
                }
            }
            return result;
        }

        private async Task<List<string>> getTotalNumOfObjectsForEachTableAsync()
        {
            List<string> result = new List<string>();
            FeedIterator<DatabaseProperties> dbIterator = myCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties currentDBProp in await dbIterator.ReadNextAsync())
                {

                    Database databaseRefObj = myCosmosClient.GetDatabase(currentDBProp.Id);
                    FeedIterator<ContainerProperties> tableIterator =
                        databaseRefObj.GetContainerQueryIterator<ContainerProperties>();
                    while (tableIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties currentTableProp in await tableIterator.ReadNextAsync())
                        {
                            int totalNumOfObjInCurrentTable = 0;
                            Microsoft.Azure.Cosmos.Container tableRefObj = myCosmosClient.GetContainer(currentDBProp.Id, currentTableProp.Id);
                            FeedIterator<object> objIterator = tableRefObj.GetItemQueryIterator<object>();
                            while (objIterator.HasMoreResults)
                            {
                                foreach (object currentobj in await objIterator.ReadNextAsync())
                                    totalNumOfObjInCurrentTable++;

                            }
                            result.Add($"DB '{currentDBProp.Id}' -Table '{currentTableProp.Id}' - '{totalNumOfObjInCurrentTable}' objects");
                        }
                    }
                }
            }
            return result;

        }

        private void tabPage3_Enter(object sender, EventArgs e)
        {
            LoadEx38DataAsync();
        }
        private string selectedDB;
        private string selectedTable;
        private void dataGridView_Ex38_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                selectedDB =
                    dataGridView_Ex38.Rows[e.RowIndex]
                        .Cells["DatabaseName"].Value.ToString();

                selectedTable =
                    dataGridView_Ex38.Rows[e.RowIndex]
                        .Cells["ContainerName"].Value.ToString();

                WriteToLog($"User selected DB '{selectedDB}' and Table '{selectedTable}'");

                MessageBox.Show(
                    $"Selected DB: {selectedDB}\nSelected Table: {selectedTable}",
                    "Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                this.Text = $"DB: {selectedDB}  Table: {selectedTable}";
            }
            catch (Exception ex)
            {
                WriteToLog("ERROR selecting DB/Table: " + ex.Message);

                MessageBox.Show(
                    "Failed to select database/table.\nCheck log file.",
                    "Selection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }


    }
}
