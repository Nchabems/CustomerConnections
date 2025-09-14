# -*- coding: utf-8 -*-
"""
Created on Mon Oct 25 09:41:43 2021

@author: MokwenIG
"""
from autoquotation import DBManager
from docx import Document
import sys
from datetime import datetime
import os
import webbrowser

def update_font(document: Document, table_index: int, row: int, column: int) -> None:
    document.tables[table_index].cell(row, column).paragraphs[0].runs[0].font.name = 'Arial'
    return

def convert_to_datetime(date_str: str) -> datetime:
    try:
        return datetime.strptime(date_str, "%Y-%m-%d")  # Adjust the format as needed
    except ValueError:
        return None

db_manager = DBManager('Report1QuotationNew', "Quotation ID")
quot_id = sys.argv[1]  # quotation id from C#
quot_info = db_manager.get_row_data(quot_id)
root_dir = r'C:\inetpub\wwwroot\test.customerconnections\wwwroot\CustomerQuotations'
# root_dir = r'C:\Users\SimamaMF\source\repos\CustomerConnections\CustomerConnections\wwwroot\CustomerQuotations'

if not quot_info.empty:
    index = quot_info.index[0]
    pcr_document = Document(
        f'C:\\inetpub\\wwwroot\\test.customerconnections\\wwwroot\\quotation templates\\PCR-Template.docx')

    planner = quot_info[quot_info.columns[8]][index]
    pcr_document.tables[0].cell(1, 1).text = planner
    update_font(pcr_document, 0, 1, 1)

    pcr_document.tables[0].cell(3, 1).text = quot_info[quot_info.columns[7]][index]
    update_font(pcr_document, 0, 3, 1)

    pcr_document.tables[0].cell(5, 1).text = quot_info[quot_info.columns[9]][index]
    update_font(pcr_document, 0, 5, 1)

    date_str = quot_info[quot_info.columns[44]][index]
    date = convert_to_datetime(date_str)
    if date:
        pcr_document.tables[0].cell(5, 4).text = date.strftime("%d %B %Y")
    else:
        pcr_document.tables[0].cell(5, 4).text = "N/A"  # or handle the error as needed
    update_font(pcr_document, 0, 5, 4)

    proj = quot_info[quot_info.columns[1]][index]
    pcr_document.tables[0].cell(6, 1).text = proj
    update_font(pcr_document, 0, 6, 1)

    pcr_document.tables[0].cell(12, 1).text = quot_info[quot_info.columns[133]][index]
    update_font(pcr_document, 0, 12, 1)
    pcr_document.tables[0].cell(14, 1).text = quot_info[quot_info.columns[134]][index]
    update_font(pcr_document, 0, 14, 1)
    pcr_document.tables[0].cell(15, 1).text = quot_info[quot_info.columns[135]][index]
    update_font(pcr_document, 0, 15, 1)
    pcr_document.tables[0].cell(16, 1).text = quot_info[quot_info.columns[136]][index]
    update_font(pcr_document, 0, 16, 1)

    db_manager = DBManager('Planner', 'Planner')
    plner_info = db_manager.get_row_data(planner)
    index = plner_info.index[0]

    pcr_document.tables[0].cell(2, 1).text = plner_info[plner_info.columns[1]][index] + '@eskom.co.za'
    update_font(pcr_document, 0, 2, 1)
    pcr_document.tables[0].cell(2, 4).text = plner_info[plner_info.columns[2]][index]
    update_font(pcr_document, 0, 2, 4)

    new_file_path = f'{root_dir}\\{sys.argv[1].replace("/", "")}\\PCR\\PCR-{proj}.docx'
    pcr_document.save(new_file_path)

    # Print the new file path for debugging
    #print(f"New file path: {new_file_path}")

    # Ensure the path is formatted correctly as a file URL
    file_url = 'file://' + new_file_path.replace("\\", "/")

    # Open the file in the default application
    webbrowser.open_new(file_url)
else:
    print("No data found for the given Quotation ID.")