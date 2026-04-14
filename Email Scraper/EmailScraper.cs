using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Email_Scraper
{
    public partial class EmailScraper : Form
    {
        public EmailScraper()
        {
            InitializeComponent();
        }

        private void btnScrape_Click(object sender, EventArgs e)
        {
            // Clear the list box before adding new items
            lstEmails.Items.Clear();
            // Create a RestClient to make the HTTP request
            var client = new RestClient();
            // Gets the text from the textbox, and checks if the url is valid using the regular expression
            var html = txtHTML.Text;
            var htmlRegex = "^(https?:\\/\\/)?([\\w.-]+)\\.([a-zA-Z]{2,})(\\/[\\w\\-.~:/?#[\\]@!$&'()*+,;=]*)?$";
            var isURL = Regex.IsMatch(html, htmlRegex);

            if (isURL)
            {
                //Try catch to try to execute the request, and if it fails, it will catch the exception and print the message in the console
                try
                {
                    var response = client.Execute(new RestRequest(html));
                    var emailRegex = "[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}";
                    // List of emails that are found in the response content, if it matches it casts it to a match,
                    // and then selects the value of the match, and then it removes duplicates and converts it to a list
                    var emails = Regex.Matches(response.Content, emailRegex)
                        .Cast<Match>()
                        .Select(m => m.Value)
                        .Distinct()
                        .ToList();
                    // Adds the emails to the list box, if there are no emails found, it will show a message box
                    foreach (string email in emails)
                    {
                        lstEmails.Items.Add(email);
                    }
                    if(lstEmails.Items.Count == 0)
                    {
                        MessageBox.Show("No email addresses found.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }
            else
            {
                MessageBox.Show("Please enter a valid URL.");
            }
        }
    }
}