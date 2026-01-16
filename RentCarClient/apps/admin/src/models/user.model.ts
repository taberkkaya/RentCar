import { EntityModel } from "./entity.model";

export interface UserModel extends EntityModel {
    firstName: string;
    lastName: string;
    fullName: string;
    userName: string;
    email: string;
    branchId: string | null;
    roleId: string;
    branchName: string;
    roleName: string;
}

export const initialUser : UserModel = {
    id: '',
    firstName : '',
    lastName: '',
    fullName: '',
    userName : '',
    email: '',
    branchId: null,
    roleId: '',
    branchName : '',
    roleName: '',
    isActive: true,
    createdAt: '',
    createdBy: '',
    createdFullName: ''
}