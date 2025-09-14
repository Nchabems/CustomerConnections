# -*- coding: utf-8 -*-
"""
Created on Tue Feb 22 15:19:49 2022

@author: MokwenIG
"""
import os
from docx import Document
from autoquotation import DBManager
import sys
from datetime import datetime

def update_font(document:Document, row:int, column:int)->None:
    document.tables[0].cell(row,column).paragraphs[0].runs[
        0].font.name = 'Arial'
    return

def convert_to_datetime(date_str: str) -> datetime:
    try:
        return datetime.strptime(date_str, "%Y-%m-%d")  # Adjust the format as needed
    except ValueError:
        return None
    
db_manager = DBManager('Report1QuotationNew', "Quotation ID")
quot_id = sys.argv[1] # quotation id from C#  
quot_info = db_manager.get_row_data(quot_id)
root_dir = r'C:\inetpub\wwwroot\test.customerconnections\wwwroot\CustomerQuotations'
#root_dir = r'C:\Users\SimamaMF\source\repos\CustomerConnections\CustomerConnections\wwwroot\CustomerQuotations'

if not quot_info.empty:
    index = quot_info.index[0]
    filename = "Project Milestone-Template.docx"
    milestone_document = Document(
        f'C:\\inetpub\\wwwroot\\test.customerconnections\\wwwroot\\quotation templates\\{filename}')
    table  = milestone_document.tables[0]    
    
    proj = quot_info[quot_info.columns[1]][index]
    table.cell(0,1).text = proj
    
    table.cell(1,1).text = quot_info[quot_info.columns[9]][index]
    table.cell(2,1).text = quot_info[quot_info.columns[8]][index]
    table.cell(3,1).text = quot_info[quot_info.columns[5]][index]
    table.cell(4,1).text = quot_info[quot_info.columns[6]][index]
    
    # Properly convert the value to integer if it's a float string
    try:
        days = int(float(quot_info[quot_info.columns[19]][index]))
        table.cell(5, 1).text = str(days)
    except ValueError as e:
        print(f"Error converting value to int: {e}")
        table.cell(5, 1).text = "N/A"  # or handle the error as needed

    table.cell(6, 1).text = quot_info[quot_info.columns[3]][index]

    # Convert date strings to datetime objects
    date_str = quot_info[quot_info.columns[22]][index]
    date = convert_to_datetime(date_str)
    if date: 
        table.cell(7, 1).text = date.strftime("%d %B %Y")
    else:
        table.cell(7, 1).text = "N/A"  # or handle the error as needed

    date_str = quot_info[quot_info.columns[11]][index]
    date = convert_to_datetime(date_str)
    if date: 
        table.cell(8, 1).text = date.strftime("%d %B %Y")
    else:
        table.cell(8, 1).text = "N/A"  # or handle the error as needed

    date_str = quot_info[quot_info.columns[12]][index]
    date = convert_to_datetime(date_str)
    if date: 
        table.cell(9, 1).text = date.strftime("%d %B %Y")
    else:
        table.cell(9, 1).text = "N/A"  # or handle the error as needed
    
    filename = f"Project Milestone-{proj}.docx"
    
    milestone_document.save(
        f'{root_dir}\\{sys.argv[1].replace("/","")}\\Milestone\\{filename}')
    
    