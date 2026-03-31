#include <stdio.h>
int main(void){
    int num;
    printf("Insert the number of lines: ");
    scanf("%d", &num);
    printf("[START]\n");
    for(int i = 1; i <= num; i ++){
        for(int j = num; j >= 1; j--){
            if( j <= i){
                printf("*");
            }else{
                printf(" ");
            }
            if(j == 1){
                printf("\n");
            }
        }
    }
    printf("[CHANGE]\n");
    for(int i = 1; i <= num; i ++){
        for(int j = num; j >= 1; j--){
            if( j <= i){
                printf("*");
            }else{
                printf(" ");
            }
            
            if(j == 1){
                for(int k = 1; k <= i -1; k++){
                    printf("*");
                }            
                printf("\n");
            }
        }
    }
    return 0;
}