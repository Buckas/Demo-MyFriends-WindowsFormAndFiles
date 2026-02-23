using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demo_MyFriends_WindowsFormAndFiles
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //Declare class level variables to hold the paths to the MyDocuments folder, MyFriends folder, and MyFriends.csv file
        string myDocumentsPath;
        string myFriendsFolderPath;
        string myFriendsFilePath;

        /// <summary>
        /// Handles the Click event for the 'Add Friend' button, validating user input and adding the friend's name to
        /// the list.
        /// </summary>
        /// <remarks>Both the given name and family name must be entered for the friend's name to be
        /// appended to the list. The friend's name is added in the format "GivenName, FamilyName".</remarks>
        /// <param name="sender">The source of the event, typically the 'Add Friend' button control.</param>
        /// <param name="e">The event data associated with the button click.</param>
        private void btnAddFriend_Click(object sender, EventArgs e)
        {
            //Validate that data is entered in both text boxes

            if (txtInputFamilyName.Text == "" && txtInputGivenName.Text == "")
            {
                MessageBox.Show("Please enter both a given name and a family name for your friend.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (txtInputFamilyName.Text == "")
            {
                MessageBox.Show("Please enter a family name for your friend.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (txtInputGivenName.Text == "")
            {
                MessageBox.Show("Please enter a given name for your friend.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                //Append the friend to the multiline text box (txtMyFriends) in the format "GivenName, FamilyName"
                txtMyFriends.Text += $"{txtInputFamilyName.Text}, {txtInputGivenName.Text}{Environment.NewLine}";
            }
        }

        /// <summary>
        /// Handles the Click event of the Load Data button, loading friend data from a CSV file in the user's
        /// MyDocuments\MyFriends folder and displaying it in a multiline text box.
        /// </summary>
        /// <remarks>If the MyFriends folder does not exist, it is created automatically. If the friends
        /// data file is not found, a message box is displayed to inform the user.</remarks>
        /// <param name="sender">The source of the event, typically the Load Data button.</param>
        /// <param name="e">An EventArgs object that contains the event data.</param>
        private void btnLoadDataFromFile_Click(object sender, EventArgs e)
        {
            //Get environment path to MyDocuments folder
            myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            //Add folder to MyFriends
            myFriendsFolderPath = System.IO.Path.Combine(myDocumentsPath, "MyFriends");
            //Add file name to folder path
            myFriendsFilePath = System.IO.Path.Combine(myFriendsFolderPath, "MyFriends.csv");

            //check if MyFriend Folder exists if not create it
            if (!System.IO.Directory.Exists(myFriendsFolderPath))
            {
                System.IO.Directory.CreateDirectory(myFriendsFolderPath);
            }

            //check if file exists before trying to read it
            if (!System.IO.File.Exists(myFriendsFilePath))
            {
                MessageBox.Show("No friends data file found. Please save your friends list to a file first.", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                //Read the contents of the file and display it in the multiline text box (txtMyFriends)
                //Loop over the file reading each line to append it to the text box - the CSV file is formatted
                //with each friend's name on a new line, and is "Family name, Given name"
                //The multiline text box it "Given Name Family Name" so we need to split the line on the comma
                //and reformat it before appending it to the text box
                using (StreamReader streamReaderForMyFriendsCSV = new StreamReader("MyFriends.csv"))
                {
                    bool fileHasContent = true;
                    while (fileHasContent)
                    {
                        string line = streamReaderForMyFriendsCSV.ReadLine();
                        //Check for end of file - if the line is null, we have reached the end of the file and should stop reading
                        if (line == null)
                        {
                            fileHasContent = false;
                        }
                        else
                        {
                            //Split the line on the comma and reformat it before appending it to the text box
                            string[] nameParts = line.Split(',');
                            if (nameParts.Length == 2)
                            {
                                string familyName = nameParts[0].Trim();
                                string givenName = nameParts[1].Trim();
                                txtMyFriends.Text += $"{givenName} {familyName}{Environment.NewLine}";
                            }
                        }
                    }

                }
            }
        }

        /// <summary>
        /// Handles the Click event of the Save Data to File button, initiating the process to persist user data to a
        /// file.
        /// </summary>
        /// <remarks>Use this method in a user interface context where user data needs to be saved to a
        /// file. Ensure that the application has the necessary file system permissions before invoking this
        /// operation.</remarks>
        /// <param name="sender">The source of the event, typically the button that was clicked.</param>
        /// <param name="e">An EventArgs object that contains the event data.</param>
        private void btnSaveDataToFile_Click(object sender, EventArgs e)
        {
            //Check that MyFriendsFolder path and MyFriendsFilePath variables are set - if not, set them
            if (string.IsNullOrEmpty(myFriendsFolderPath) || string.IsNullOrEmpty(myFriendsFilePath))
            {
                //Get environment path to MyDocuments folder
                myDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                //Add folder to MyFriends
                myFriendsFolderPath = System.IO.Path.Combine(myDocumentsPath, "MyFriends");
                //Add file name to folder path
                myFriendsFilePath = System.IO.Path.Combine(myFriendsFolderPath, "MyFriends.csv");
            }

            //Check that the MyFriendsFolderexists - if not, create it
            if (!System.IO.Directory.Exists(myFriendsFolderPath))
            {
                System.IO.Directory.CreateDirectory(myFriendsFolderPath);
            }

            //Write the contents of the multiline text box (txtMyFriends) to the file, overwriting any existing content
            //Loop over the lines in the text box and write each line to the file in the format "Family name, Given name"
            using (StreamWriter streamWriterForMyFriendsCSV = new StreamWriter("MyFriends.csv"))
            {

                //Loop over the lines in the text box and write each line to the file in the format "Family name, Given name"
                foreach (string line in txtMyFriends.Lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        string[] nameParts = line.Split(' ');
                        if (nameParts.Length >= 2)
                        {
                            string givenName = nameParts[0].Trim();
                            string familyName = nameParts[1].Trim();
                            streamWriterForMyFriendsCSV.WriteLine($"{familyName}, {givenName}");
                        }
                    }
                }


            }
        }
    }
}