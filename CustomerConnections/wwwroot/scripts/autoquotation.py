# -*- coding: utf-8 -*-
"""
Created on Mon Oct 25 09:41:43 2021

@author: MokwenIG
"""
import pyodbc
import pandas as pd
from typing import Union

class DBManager:
    '''
    Note: 'DRIVER={ODBC Driver 17 for SQL Server};' for latest windows machines
    and 'DRIVER={ODBC Driver 13 for SQL Server};' for mp2vmsd212 server.
    To check the version of sql server type odbc and select drivers tap.
    Scroll down to locate the drivers
    '''
        
    def __init__(self, db_table:str, key_column:str):
        conn_str = (
            r'DRIVER={ODBC Driver 13 for SQL Server};' 
            r'SERVER=mp2vmsd212,21533;'
            r'DATABASE=Grid Planning;'
            r'Trusted_Connection=yes;'
        )

        try:
            conn = pyodbc.connect(conn_str)
        except pyodbc.OperationalError as e:
            print("Please ensure you are connected to the Eskom network (VPN)")
            raise e

        cursor = conn.cursor()
        columns = [column.column_name for column in cursor.columns(table=db_table)]
        cursor.execute(f"SELECT * FROM {db_table}")
        data = pd.DataFrame.from_records(cursor.fetchall(), columns=columns)
        
        # Convert all columns to string dtype to avoid FutureWarning
        data = data.astype(str)
        data.fillna('', inplace=True)

        self.__cursor = cursor
        self.__db_table = db_table
        self.__data = data
        self.__key_column = key_column

    def get_data(self) -> pd.DataFrame:
        return self.__data.copy(deep=True)

    def get_row_data(self, key: str) -> pd.DataFrame:
        data = self.__data.copy(deep=True)
        return data[data[self.__key_column] == key]

    def update(self, update_column: str, value: Union[str, float, int], key: str) -> None:
        self.__cursor.execute(
            f"UPDATE {self.__db_table} SET [{update_column}] = ? WHERE [{self.__key_column}] = ?", (value, key)
        )
        self.__cursor.commit()