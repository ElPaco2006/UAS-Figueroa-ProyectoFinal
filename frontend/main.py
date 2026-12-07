import json

import PySimpleGUI as sg
from api import APIRequest

API_URL = "http://localhost:5174/api/login"


def main():
    layout = [
        [sg.Text('Nombre de Usuario')],
        [sg.InputText(key='-USERNAME-')],
        [sg.Text('Contraseña')],
        [sg.InputText(key='-PASSWORD-', password_char='*')],
        [sg.Button('Submit'), sg.Button('Cancel')]
    ]
    window = sg.Window('Proyecto Final', layout)
    while True:
        event, values = window.read()
        if event == sg.WIN_CLOSED:
            break

        if event == 'Submit':
            status_code, response = (APIRequest('login', 'GET')
                                     .add_param('username', values['-USERNAME-'])
                                     .add_param('password', values['-PASSWORD-']).call())

            if status_code == 200:
                print(response)

            print('The events was ', event, 'You input', values['-USERNAME-'], values['-PASSWORD-'])
        else:
            print('User cancelled')


if __name__ == '__main__':
    sg.theme('DarkGrey13')
    main()
