/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 9/19/525
 * Time: 6:39 AM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace generatorHTML
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		public Random r = new Random();
		void Button1Click(object sender, EventArgs e)
		{
			for(int i = 0 ; i < 250;i++)
			{
				int x = r.Next(2,5);
				int y = r.Next(2,25);
				this.button1.Width = (this.Width/2)/(2+x);
				this.button1.Height = (this.Height/2)/(2+y);
				
				x = r.Next(2,5);
				y = r.Next(2,25);
				this.button2.Width = (this.Width/2)/(2+x);
				this.button2.Height = (this.Height/2)/(2+y);
				this.button2.Top = this.button1.Top + this.button1.Height+2;
				
				x = r.Next(2,5);
				y = r.Next(2,25);		
				this.button3.Width = (this.Width/2)/(2+x);
				this.button3.Height = (this.Height/2)/(2+y);
					this.button3.Top = this.button2.Top + this.button2.Height+2;
				
					x = r.Next(2,5);
				y = r.Next(2,25);	
				this.button4.Width = (this.Width/2)/(2+x);
				this.button4.Height = (this.Height/2)/(2+y);
					this.button4.Top = this.button3.Top + this.button3.Height+2;
					
					x = r.Next(2,5);
				y = r.Next(2,25);	
				this.button5.Width = (this.Width/2)/(2+x);
				this.button5.Height = (this.Height/2)/(2+y);
					this.button5.Top = this.button4.Top + this.button4.Height+2;
					
					x = r.Next(2,5);
				y = r.Next(2,25);	
				this.button6.Width = (this.Width/2)/(2+x);
				this.button6.Height = (this.Height/2)/(2+y);
					this.button6.Top = this.button5.Top + this.button5.Height+2;
					
					x = r.Next(2,5);
				y = r.Next(2,25);	
				this.button7.Width = (this.Width/2)/(2+x);
				this.button7.Height = (this.Height/2)/(2+y);
					this.button7.Top = this.button6.Top + this.button6.Height+2;
					
					x = r.Next(2,5);
				y = r.Next(2,25);	
				this.button8.Width = (this.Width/2)/(2+x);
				this.button8.Height = (this.Height/2)/(2+y);
					this.button8.Top = this.button7.Top + this.button7.Height+2;
					Refresh();
			}
		}
		
	}
}
