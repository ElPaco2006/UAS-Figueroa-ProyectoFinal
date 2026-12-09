from fileinput import filename

import PySimpleGUI as sg
from form_manager import Form, change_form, form_loop
from api import APIRequest


class FilesForm(Form):
    def __init__(self, username):
        super().__init__()
        self.username = username
        self.files = []

        self.__get_files_list()
        self.window = sg.Window('Archivos', self.__build_layout())

    def handle_event(self, event, values):
        match event:
            case '-FILES-':
                files = values['-FILES-']
                if len(files) > 0:
                    file = files[0]
                    change_form(FileForm(self.username, file))

            case 'Regresar':
                from Forms.main import MainForm
                change_form(MainForm(self.username))

    def __build_layout(self):
        layout = [
            [sg.Text(f'Archivos de {self.username}')],
            [sg.Listbox(self.files, key='-FILES-', enable_events=True, select_mode='LISTBOX_SELECT_MODE_SINGLE',
                        size=(30, 15))],
            [sg.Button('Regresar')],
        ]

        return layout

    def __get_files_list(self):
        status_code, data = APIRequest(f'{self.username}/files', 'GET').call()
        if status_code == 200:
            self.files = data['files']
        elif status_code == 204:
            self.files = []


class FileForm(Form):
    def __init__(self, username, filename):
        super().__init__()
        self.username = username
        self.filename = filename

        self.window = sg.Window(filename, self.__build_layout())

    def handle_event(self, event, values):
        match event:
            case 'Modificar':
                change_form(FileEditForm(self.filename, self.username))
            case 'Eliminar':
                status_code, _ = APIRequest(f'{self.username}/files/{self.filename}', 'DELETE').call()
                if status_code == 204:
                    sg.popup_ok('Archivo eliminado con exito.')
                    change_form(FilesForm(self.username))
            case 'Regresar':
                change_form(FilesForm(self.username))

    def __build_layout(self):
        FIELD_SIZE = 30
        layout = [
            [sg.Push(), sg.Text('Nombre del Archivo:'), sg.Text(self.filename, size=FIELD_SIZE)],
            [sg.Push(), sg.Text('Usuario:'), sg.Text(self.username, size=FIELD_SIZE)],
            [sg.Button('Modificar'), sg.Button('Eliminar')],
            [sg.Button('Regresar')]
        ]

        return layout

class FileEditForm(Form):
    def __init__(self, filename, owner):
        super().__init__()
        self.filename = filename
        self.owner = owner
        self.window = sg.Window(filename, self.__build_layout())

    def handle_event(self, event, values):
        match event:
            case 'Confirmar cambios':
                _filename = values['-FILENAME-']

                if not _filename: _filename = '__keep__'

                status_code, result = (
                    APIRequest(f'{self.owner}/products/{self.filename}', 'PATCH')
                    .add_param('filename', _filename)
                    .call()
                )

                if status_code == 200:
                    sg.popup_ok('Archivo modificado con exito.')
                    change_form(FileForm(result['owner'], result['filename']))

            case 'Regresar':
                change_form(FileForm(self.owner, self.filename))

    def __build_layout(self):
        FIELD_SIZE = 30
        FOO = 18
        layout = [
            [
                sg.Text('Nombre del Archivo:', justification='right', size=FOO),
                sg.InputText(self.filename, key='-FILENAME-', size=FIELD_SIZE)
            ],
            [sg.Button('Confirmar cambios')],
            [sg.Button('Regresar')]
        ]

        return layout


if __name__ == '__main__':
    change_form(FilesForm('ElPaco2006'))
    form_loop()
