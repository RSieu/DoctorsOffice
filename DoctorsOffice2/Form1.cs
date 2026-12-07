using System;
using System.Drawing;
using System.Windows.Forms;

namespace DoctorsOffice
{
    public partial class Form1 : Form
    {
        string selectedPlan = DoctorOffice.PLAN_NONE;
        private string transactionFileName = "TransactionOutput.txt";
        private string insuranceConfigFile = "InsuranceInput.txt";
        private const int LISTBOX = 1;
        private const int FILE = 2;
        private const int BOTH = 3;
        public Form1()

        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // 1. Read inputs from the form (The receptionist collecting raw data)

            string inputName = txtPatientName.Text;

            //stage 3

            bool isCostValid = decimal.TryParse(txtVisitCost.Text, out decimal inputCost);
            //decimal tempCopayRate = 0.25m; // killed for stage 3

            // 2. Print a fresh clipboard and write the inputs onto it
            if (isCostValid)
            {
                DoctorOffice patientClipboard = new DoctorOffice(inputName, inputCost, selectedPlan);

                // Output
                outputMsg("************** Transaction Output at " + DateTime.Now.ToString("G") + " ****************", FILE);
                outputMsg(patientClipboard.ToString(), BOTH);
            }
            else
            {
                outputMsg("Please enter a valid cost for the office visit.", LISTBOX);
            }

        }
        private void outputMsg(string msg, int type)
        {
            StreamWriter sw;
            if (type == FILE || type == BOTH)
            {
                sw = File.AppendText(transactionFileName);
                sw.WriteLine(msg);
                sw.Close();
            }
            if (type == LISTBOX || type == BOTH)
            {
                string[] lines = msg.Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    lstOutput.Items.Add(lines[i]);
                }
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPatientName.Clear();
            txtVisitCost.Clear();
            lstOutput.Items.Clear();
            radNone.Checked = true;
            txtPatientName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Stage 3: Message box for quitting
            DialogResult response = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (response == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void txtPatientName_Enter(object sender, EventArgs e)
        {
            txtPatientName.BackColor = Color.LightYellow;
        }

        private void txtPatientName_Leave(object sender, EventArgs e)
        {
            txtPatientName.BackColor = Color.White;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radHMO_CheckedChanged(object sender, EventArgs e)
        {
            if (radHMO.Checked)
            {
                selectedPlan = DoctorOffice.PLAN_HMO; //if the radio button is checked, set the selectedPlan variable to the HMO plan constant defined in the DoctorOffice class.
            }
        }

        private void radPPO_CheckedChanged(object sender, EventArgs e)
        {
            if (radPPO.Checked)
            {
                selectedPlan = DoctorOffice.PLAN_PPO;
            }
        }
        private void radNone_CheckedChanged(object sender, EventArgs e)
        {
            if (radNone.Checked)
            {
                selectedPlan = DoctorOffice.PLAN_NONE;
            }
            //when using if statements need brackets.
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            radNone.Checked = true;
            StreamReader sr;
            bool fileExists = false;
            int numTries = 0;
            const int MAX_TRIES = 3;

            do //post-test loop:
            {
                try // try-catch block handles file not found exception. It will try to read the file and if it fails it will.
                {
                    numTries++;
                    sr = File.OpenText(insuranceConfigFile);
                    //if the file is found,
                    fileExists = true;

                    string temp = sr.ReadLine();
                    DoctorOffice.HmoCoverageRate = decimal.Parse(temp);
                    temp = sr.ReadLine();
                    DoctorOffice.PpoCoverageRate = decimal.Parse(temp);
                    temp = sr.ReadLine();
                    DoctorOffice.NoneCoverageRate = decimal.Parse(temp);

                    sr.Close();
                }
                catch (FileNotFoundException ex)
                {
                    if (numTries <= MAX_TRIES)
                    {
                        MessageBox.Show("The configuration file " + insuranceConfigFile +
                    " was not found. Please select the file.\nThe message was " + ex.Message,
                    "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        openFileDialog1.InitialDirectory = Directory.GetCurrentDirectory();
                        openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                        openFileDialog1.ShowDialog();
                        insuranceConfigFile = openFileDialog1.FileName;
                    }
                    else
                    {
                        DoctorOffice.HmoCoverageRate = 0.15m;
                        DoctorOffice.PpoCoverageRate = 0.25m;
                        DoctorOffice.NoneCoverageRate = 1.00m;
                        fileExists = true;
                    }
                }
            } while (!fileExists);


        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void lblPatientName_Click(object sender, EventArgs e)
        {

        }

        private void printLogFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // This is the max number of lines to be read in
            const int MAX_LINES = 1000;
            // This declares an array of strings to hold ALL the lines of the file
            string[] logLines = new string[MAX_LINES];
            // This keeps track of how many lines are actually read in
            int numLines = 0;

            StreamReader sr = File.OpenText(transactionFileName);
            while (!sr.EndOfStream)
            {
                logLines[numLines] = sr.ReadLine();

                // Increment the counter at the very end of the loop
                numLines++;
            }
            sr.Close();

            lstOutput.Items.Clear();

            // Number of lines the beginning and end of the transaction are from the Insurance Type line
            // [i - 2] ************** Transaction Output at ... ****************
            // [i - 1] Patient Name:      ...
            // [i]     Insurance Type:    HMO / PPO / None
            // [i + 1] Copay Rate:        ...
            // [i + 2] Visit Cost:        ...
            // [i + 3] Insurance Portion: ...
            // [i + 4] Patient Copay:     ...
            int begTrans = 2;
            int endTrans = 4;

            // This loop goes through each line read in
            for (int i = 0; i < numLines; i++)
            {
                // Determine if the line is the radio button line and
                // if the transaction matches the current radio button
                if (logLines[i].Contains("Insurance Type:    " + selectedPlan))
                {
                    for (int j = i - begTrans; j <= i + endTrans; j++)
                    {
                        outputMsg(logLines[j], LISTBOX);
                    }

                    // Advance i past the lines that were just printed
                    i = i + endTrans;
                }
            }
        }
    }
}
//a namespace is a container that holds classes, variables, and properties
//Public Classes are Completely open. Acessible from any procedure, class, or external program that references your code.
//a class is the abstract blueprint.and object is the concrete item built for that blueprint. -- defines structure dictates what properties (variables) and methods (actions) must exist
//contains no actual data values for those properties
//exists as a single static definition in your code.