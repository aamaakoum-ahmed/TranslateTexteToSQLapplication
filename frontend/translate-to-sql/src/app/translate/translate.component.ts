import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ChatMessage } from './chat-message.model';

interface ConversationMock {
  id : number;
  title : string;
  date : string;
}

@Component({
  selector: 'app-translate',
  standalone : true,
  imports: [CommonModule, FormsModule],  
  templateUrl: './translate.component.html',
  styleUrls: ['./translate.component.css']  
})
export class TranslateComponent {
  messages : ChatMessage[] = [];
  userInput : string = '';
  isProcessing : boolean = false;
  isHistoryOpen : boolean = false;
  isTablesOpen : boolean = false;

  // un historique pour le test todo a remplacer par API
  conversation : ConversationMock[] = [
    {id: 1, title: 'Requete Client 2026', date: '2026-12-15'},
    {id: 2, title: 'Consultation table Vente', date: '2026-12-17'},
    {id: 3, title: 'Liste des tables existantes', date: '2026-12-21'}
  ]

  private scrollToButton () : void {
    setTimeout(() => {
      const elem = document.querySelector('.chat-message');
      if (elem) elem.scrollTop = elem.scrollHeight;
    }, 0);
  }

  onSend(): void {
    const content = this.userInput.trim();
    if (!content || this.isProcessing) return;

    this.messages.push({
      id : crypto.randomUUID(),
      role : 'user',
      content,
      timestamp : new Date()
    });

    this.userInput = '';
    this.isProcessing = true;

    // simulation de traitement sera remplacer par API/NPL +tard
    setTimeout(() => {
      this.messages.push({
        id : crypto.randomUUID(),
        role : 'assistant',
        content : 'Traitement SQL en cours de dev ',
        timestamp : new Date()
      });
      this.isProcessing = false;
      this.scrollToButton();
    }, 800);
    this.scrollToButton();
  }

  onKeydown (event : KeyboardEvent) : void {
    if (event.key === 'Enter' && !event.shiftKey) {
      this.onSend();
    }
  }

  toggleHistory() : void {
    this.isHistoryOpen = !this.isHistoryOpen;
  }
  
  toggleTables() : void {
    this.isTablesOpen = !this.isTablesOpen;
  }

  closeHistory() : void {
    this.isHistoryOpen = false;
  }

  selectConversation(conv : ConversationMock) : void {
    this.isHistoryOpen = false;
  }
}
